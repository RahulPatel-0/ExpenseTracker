using FluentValidation;
using Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Validators
{
    public class GetSummaryReqValidator : AbstractValidator<GetSummaryRequest>
    {
        public GetSummaryReqValidator()
        {
            RuleFor(x => x)
                .Must(x => x.Year.HasValue == x.Month.HasValue)
                .WithMessage("Provide both year and month, or neither.");

            RuleFor(x => x.Month)
                .InclusiveBetween(1, 12).When(x => x.Month.HasValue)
                .WithMessage("Month must be between 1 and 12.");

            RuleFor(x => x.Year)
                .InclusiveBetween(2000, 2100).When(x => x.Year.HasValue)
                .WithMessage("Year must be between 2000 and 2100.");
        }
    }
}
