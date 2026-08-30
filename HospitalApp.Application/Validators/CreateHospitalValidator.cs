using FluentValidation;
using HospitalApp.Application.DTOs.Hospital;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Application.Validators
{
    public class CreateHospitalValidator : AbstractValidator<CreateHospitalDto>
    {
        public CreateHospitalValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Hastane ismi boş bırakılamaz.");
            RuleFor(x => x.Name).MaximumLength(150).WithMessage("Hastane ismi 150 karakterden fazla olamaz.");
            RuleFor(x => x.DistrictId).NotEmpty().WithMessage("Konum seçimi boş bırakılamaz.");
        }
    }
}
