using FluentValidation;
using Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Validators
{
    public class CreateCategoryReqValidator:AbstractValidator<CreateCategoryRequest>
    {
        public CreateCategoryReqValidator() 
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Category name is required.")
                    .MaximumLength(50).WithMessage("Category name must not exceed 50 characters.");
        }
    }
}
