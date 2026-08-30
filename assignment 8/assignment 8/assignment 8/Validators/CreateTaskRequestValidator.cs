using assignment_8.DTOs;
using FluentValidation;

namespace assignment_8.Validators
{
    public class CreateTaskRequestValidator : AbstractValidator<CreateTaskRequest>
    {
        public CreateTaskRequestValidator()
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

            RuleFor(x => x.UserId)
                .GreaterThan(0).WithMessage("UserId is required.");
        }
    }
}