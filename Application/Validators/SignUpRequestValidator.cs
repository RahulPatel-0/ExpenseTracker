using FluentValidation;
using Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Validators
{
    public class SignUpRequestValidator:AbstractValidator<SignupRequest>
    {
        public SignUpRequestValidator()
        {
           RuleFor(x=>x.FullName)
                .NotEmpty().WithMessage("FullName is required")
                .MinimumLength(2).WithMessage("FullName must be at least 2 characters long")
                .MaximumLength(100).WithMessage("FullName must not exceed 100 characters");
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required")
                .EmailAddress().WithMessage("Invalid email format")
                .MaximumLength(100).WithMessage("Email must not exceed 100 characters");
            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is required")
                .MinimumLength(8).WithMessage("Password must be at least 8 characters long")
                .MaximumLength(100).WithMessage("Password must not exceed 100 characters")
                .Matches(@"[A-Z]").WithMessage("Password must contain at least one uppercase letter")
                .Matches(@"[a-z]").WithMessage("Password must contain at least one lowercase letter")
                .Matches(@"[0-9]").WithMessage("Password must contain at least one digit")
                .Matches(@"[^a-zA-Z0-9]").WithMessage("Password must contain at least one special character"); 

        }
    }
}
