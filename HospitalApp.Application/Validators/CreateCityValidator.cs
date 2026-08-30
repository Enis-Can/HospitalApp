using FluentValidation;
using HospitalApp.Application.DTOs.City;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Application.Validators
{
    public class CreateCityValidator : AbstractValidator<CreateCityDto>
    {
        public CreateCityValidator()
        {
            RuleFor(c => c.Name).NotEmpty().WithMessage("İl ismi boş bırakılamaz.");
            RuleFor(c => c.Name).MaximumLength(50).WithMessage("İl ismi 50 karakterden fazla olamaz.");
        }
    }
}
