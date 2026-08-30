using FluentValidation;
using HospitalApp.Application.DTOs.District;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Application.Validators
{
    public class CreateDistrictValidator : AbstractValidator<CreateDistrictDto>
    {
        public CreateDistrictValidator()
        {
            RuleFor(d => d.Name).NotEmpty().WithMessage("İlçe ismi boş bırakılamaz.");
            RuleFor(d => d.Name).MaximumLength(100).WithMessage("İlçe ismi 100 karakterden fazla olamaz.");
            RuleFor(d => d.CityId).NotEmpty().WithMessage("İl seçimi boş bırakılamaz.");
        }
    }
}
