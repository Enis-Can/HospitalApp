using FluentValidation;
using HospitalApp.Application.DTOs.Validator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Application.Validators
{
    public class FullNameValidator : AbstractValidator<FullNameDto>
    {
        public FullNameValidator()
        {
            RuleFor(p => p.FullName).MaximumLength(100).WithMessage("Ad soyad en fazla 100 karakter olabilir.");
        }
    }
}
