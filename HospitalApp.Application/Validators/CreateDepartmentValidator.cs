using FluentValidation;
using HospitalApp.Application.DTOs.Department;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Application.Validators
{
    public class CreateDepartmentValidator : AbstractValidator<CreateDepartmentDto>
    {
        public CreateDepartmentValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Bölüm ismi boş bırakılamaz.");
            RuleFor(x => x.Name).MaximumLength(100).WithMessage("Hastane ismi 100 karakterden fazla olamaz.");
        }
    }
}
