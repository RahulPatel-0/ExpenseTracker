using FluentValidation;
using Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Validators
{
    public class UpdateExpenseReqValidator : AbstractValidator<UpdateExpenseRequest>
    {
        public UpdateExpenseReqValidator()
        {
            RuleFor(x => x.CategoryId)
                .GreaterThan(0).WithMessage("A valid category is required.");

            RuleFor(x => x.Amount)
                .GreaterThan(0).WithMessage("Amount must be greater than zero.")
                .PrecisionScale(18, 2, false).WithMessage("Amount can have at most 2 decimal places.");

            RuleFor(x => x.ExpenseDate)
                .NotEmpty().WithMessage("Expense date is required.")
                .GreaterThan(new DateTime(2000, 1, 1)).WithMessage("Expense date is too old.")
                .LessThanOrEqualTo(_ => DateTime.UtcNow.Date.AddDays(1))
                .WithMessage("Expense date cannot be in the future.");

            RuleFor(x => x.Note)
                .MaximumLength(500).WithMessage("Note must not exceed 500 characters.");
        }
    }
}
