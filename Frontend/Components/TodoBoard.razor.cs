using Frontend.Models;
using Frontend.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace Frontend.Components;

public partial class TodoBoard : IAsyncDisposable
{
    private static readonly TodoState[] ColumnStates = [TodoState.Todo, TodoState.InProgress, TodoState.Done];

    [Inject]
    private TodoApiClient TodoApiClient { get; set; } = default!;

    private readonly List<TodoCardViewModel> _cards = [];
    private ElementReference _draftCardRef;
    private TodoCardViewModel? _draggingCard;
    private TodoCardViewModel? _draftCard;
    private DotNetObjectReference<TodoBoard>? _selfReference;
    private IJSObjectReference? _module;
    private IJSObjectReference? _draftWatcher;
    private string? _errorMessage;
    private bool _isLoading = true;
    private bool _isBusy;
    private bool _showRevertDialog;
    private bool _watchDraftOnNextRender;

    protected override async Task OnInitializedAsync()
    {
        await LoadAsync();
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            _module = await JS.InvokeAsync<IJSObjectReference>("import", "./js/board.js");
            _selfReference = DotNetObjectReference.Create(this);
        }

        if (_watchDraftOnNextRender && _draftCard is not null && _module is not null && _selfReference is not null)
        {
            _watchDraftOnNextRender = false;
            await StopWatchingDraftAsync();
            _draftWatcher = await _module.InvokeAsync<IJSObjectReference>("watchDraft", _draftCardRef, _selfReference);
        }
    }

    private async Task LoadAsync()
    {
        _errorMessage = null;
        _isLoading = true;

        try
        {
            var items = await TodoApiClient.GetTodosAsync();
            _cards.Clear();
            _cards.AddRange(items.Select(MapCard));
        }
        catch (Exception ex)
        {
            _errorMessage = ex.Message;
        }
        finally
        {
            _isLoading = false;
        }
    }

    private IReadOnlyList<TodoCardViewModel> GetStateCards(TodoState state)
    {
        return _cards
            .Where(card => card.State == state)
            .OrderByDescending(card => card.IsDraft)
            .ThenByDescending(card => card.UpdatedDate ?? card.CreatedDate)
            .ThenByDescending(card => card.CreatedDate)
            .ToList();
    }

    private int GetCardCount(TodoState state) => _cards.Count(card => card.State == state);

    private string StateLabel(TodoState state) => state switch
    {
        TodoState.Todo => "Planned work",
        TodoState.InProgress => "Active lane",
        TodoState.Done => "Finished",
        _ => "Todo state"
    };

    private string StateName(TodoState state) => state switch
    {
        TodoState.Todo => "TODO",
        TodoState.InProgress => "In Progress",
        TodoState.Done => "Done",
        _ => state.ToString()
    };

    private static string StateKey(TodoState state) => state.ToString().ToLowerInvariant();

    private string FormatDate(TodoCardViewModel card)
    {
        var label = card.UpdatedDate.HasValue ? "Updated" : "Created";
        var value = (card.UpdatedDate ?? card.CreatedDate).ToLocalTime();
        return $"{label} {value:dd-MM HH:mm}";
    }

    private async Task CreateDraftAsync()
    {
        if (_draftCard is not null || _isBusy)
        {
            return;
        }

        var draft = new TodoCardViewModel
        {
            IsDraft = true,
            State = TodoState.Todo,
            OriginalState = TodoState.Todo,
            CreatedDate = DateTime.UtcNow
        };

        _cards.Add(draft);
        _draftCard = draft;
        _showRevertDialog = false;
        _watchDraftOnNextRender = true;
        await InvokeAsync(StateHasChanged);
    }

    private void StartDrag(TodoCardViewModel card)
    {
        if (!card.CanDrag)
        {
            return;
        }

        _draggingCard = card;
        _errorMessage = null;
    }

    private void ClearDragState()
    {
        _draggingCard = null;
    }

    private bool IsDropTarget(TodoState targetState)
    {
        return _draggingCard is not null && CanMove(_draggingCard.State, targetState);
    }

    private async Task DropCardAsync(TodoState targetState)
    {
        if (_draggingCard is null)
        {
            return;
        }

        var card = _draggingCard;
        _draggingCard = null;

        if (!CanMove(card.State, targetState))
        {
            card.Error = "Only neighboring columns can exchange cards.";
            return;
        }

        var originalState = card.State;
        card.State = targetState;
        await PersistCardAsync(card, true, originalState);
    }

    private static bool CanMove(TodoState from, TodoState to)
    {
        if (from == to)
        {
            return false;
        }

        return Math.Abs((int)from - (int)to) == 1;
    }

    private async Task SaveCardAsync(TodoCardViewModel card)
    {
        await PersistCardAsync(card, false, card.OriginalState);
    }

    private async Task PersistCardAsync(TodoCardViewModel card, bool forceSave, TodoState originalState)
    {
        if (card.IsBusy || _isBusy)
        {
            return;
        }

        if (!forceSave && !card.CanSave)
        {
            return;
        }

        card.Error = null;
        card.IsBusy = true;
        _isBusy = true;

        try
        {
            TodoItemDto item;

            if (card.IsDraft)
            {
                item = await TodoApiClient.CreateTodoAsync(card.Title.Trim(), card.Description.Trim());
                _draftCard = null;
                _showRevertDialog = false;
                await StopWatchingDraftAsync();
            }
            else
            {
                item = await TodoApiClient.UpdateTodoAsync(card.Id, card.Title.Trim(), card.Description.Trim(), card.State);
            }

            ApplyServerState(card, item);
        }
        catch (Exception ex)
        {
            card.State = originalState;
            card.Error = ex.Message;
        }
        finally
        {
            card.IsBusy = false;
            _isBusy = false;
        }
    }

    private async Task DeleteCardAsync(TodoCardViewModel card)
    {
        if (card.IsBusy || _isBusy)
        {
            return;
        }

        _errorMessage = null;

        if (card.IsDraft)
        {
            _cards.Remove(card);
            _draftCard = null;
            _showRevertDialog = false;
            await StopWatchingDraftAsync();
            return;
        }

        card.IsBusy = true;
        _isBusy = true;

        try
        {
            await TodoApiClient.DeleteTodoAsync(card.Id);
            _cards.Remove(card);
        }
        catch (Exception ex)
        {
            card.Error = ex.Message;
        }
        finally
        {
            card.IsBusy = false;
            _isBusy = false;
        }
    }

    [JSInvokable]
    public Task NotifyDraftBlur()
    {
        if (_draftCard is null || _showRevertDialog)
        {
            return Task.CompletedTask;
        }

        _showRevertDialog = true;
        StateHasChanged();
        return Task.CompletedTask;
    }

    private Task KeepWorkingAsync()
    {
        _showRevertDialog = false;
        return Task.CompletedTask;
    }

    private async Task DiscardDraftAsync()
    {
        if (_draftCard is null)
        {
            _showRevertDialog = false;
            return;
        }

        _cards.Remove(_draftCard);
        _draftCard = null;
        _showRevertDialog = false;
        await StopWatchingDraftAsync();
    }

    private static TodoCardViewModel MapCard(TodoItemDto item)
    {
        var state = TodoStateExtensions.Parse(item.State);
        return new TodoCardViewModel
        {
            Id = item.Id,
            State = state,
            OriginalState = state,
            Title = item.Title,
            Description = item.Description,
            OriginalTitle = item.Title,
            OriginalDescription = item.Description,
            CreatedDate = DateTime.SpecifyKind(item.CreatedDate, DateTimeKind.Utc),
            UpdatedDate = item.UpdatedDate.HasValue ? DateTime.SpecifyKind(item.UpdatedDate.Value, DateTimeKind.Utc) : null
        };
    }

    private static void ApplyServerState(TodoCardViewModel card, TodoItemDto item)
    {
        card.Id = item.Id;
        card.Title = item.Title;
        card.Description = item.Description;
        card.CreatedDate = DateTime.SpecifyKind(item.CreatedDate, DateTimeKind.Utc);
        card.UpdatedDate = item.UpdatedDate.HasValue ? DateTime.SpecifyKind(item.UpdatedDate.Value, DateTimeKind.Utc) : null;
        card.State = TodoStateExtensions.Parse(item.State);
        card.MarkPersisted();
    }

    private async Task StopWatchingDraftAsync()
    {
        if (_draftWatcher is null)
        {
            return;
        }

        await _draftWatcher.InvokeVoidAsync("dispose");
        await _draftWatcher.DisposeAsync();
        _draftWatcher = null;
    }

    public async ValueTask DisposeAsync()
    {
        await StopWatchingDraftAsync();

        if (_module is not null)
        {
            await _module.DisposeAsync();
        }

        _selfReference?.Dispose();
    }
}
