using Backend.Contracts;
using FluentValidation;

namespace Backend.Validation;

public sealed class UpdateTodoRequestValidator : AbstractValidator<UpdateTodoRequest>
{
    public UpdateTodoRequestValidator()
    {
        RuleFor(request => request.Title)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Please enter a title.")
            .MaximumLength(50).WithMessage("Title cannot be longer than 50 characters.");

        RuleFor(request => request.Description)
            .MaximumLength(200)
            .WithMessage("Description cannot be longer than 200 characters.");

        RuleFor(request => request.State)
            .NotEmpty().WithMessage("Please choose a valid state.");
    }
}
