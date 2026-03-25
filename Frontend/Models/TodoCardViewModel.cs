namespace Frontend.Models;

public sealed class TodoCardViewModel
{
    public Guid UiKey { get; init; } = Guid.NewGuid();

    public int Id { get; set; }

    public TodoState State { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public DateTime CreatedDate { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public bool IsDraft { get; set; }

    public bool IsBusy { get; set; }

    public string? Error { get; set; }

    public string OriginalTitle { get; set; } = string.Empty;

    public string OriginalDescription { get; set; } = string.Empty;

    public TodoState OriginalState { get; set; }

    public DateTime EffectiveDate => UpdatedDate ?? CreatedDate;

    public bool IsDirty => IsDraft || Title != OriginalTitle || Description != OriginalDescription;

    public bool CanEdit => State == TodoState.Todo && !IsBusy;

    public bool CanSave => CanEdit && !string.IsNullOrWhiteSpace(Title) && IsDirty;

    public bool CanDelete => !IsBusy;

    public bool CanDrag => !IsDraft && !IsBusy;

    public void MarkPersisted()
    {
        IsDraft = false;
        OriginalTitle = Title;
        OriginalDescription = Description;
        OriginalState = State;
    }
}
