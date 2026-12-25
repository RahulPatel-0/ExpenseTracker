using FluentValidation;
using Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Validators
{
    public class RefreshTokenReqValidator:AbstractValidator<RefreshTokenRequest>
    {
        public RefreshTokenReqValidator()
        {
            RuleFor(x => x.RefreshToken)
                .NotEmpty().WithMessage("Refresh token is required.")
                .NotNull().WithMessage("Refresh token cannot be null.");
        }
    }
}
