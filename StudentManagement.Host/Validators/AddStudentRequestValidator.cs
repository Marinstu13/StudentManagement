using StudentManagement.Models.Requests;
using FluentValidation;
using System;

namespace StudentManagement.Host.Validators
{
    public class AddStudentRequestValidator : AbstractValidator<AddStudentRequest>
    {
        public AddStudentRequestValidator()
        {
            RuleFor(x => x.Name)
                .NotNull()
                .NotEmpty()
                .MaximumLength(50).WithMessage("Name cannot exceed 50 characters.")
                .MinimumLength(2).WithMessage("Name cannot be below 2 characters.")
                .WithMessage("Name is required.");

            RuleFor(x => x.Age)
                .InclusiveBetween(18, 100)
                .WithMessage("Age must be between 18 and 100.");
        }
    }
}