using assignment_8.DTOs;
using FluentValidation;

namespace assignment_8.Validators
{
    public class UpdateTaskRequestValidator : AbstractValidator<UpdateTaskRequest>
    {
        public UpdateTaskRequestValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Title is required.")
                .MaximumLength(200).WithMessage("Title cannot exceed 200 characters.")
                .Must(title => !title.Contains('<') && !title.Contains('>'))
                    .WithMessage("Title must not contain HTML tags.");

            RuleFor(x => x.DueDate)
                .GreaterThan(DateTime.UtcNow)
                    .WithMessage("Due date must be in the future.")
                .When(x => x.DueDate.HasValue);
        }
    }
}