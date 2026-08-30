using FluentValidation;
using HospitalApp.Application.DTOs.Validator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Application.Validators
{
    public class DateOfBirthValidator : AbstractValidator<DateOfBirthDto>
    {
        public DateOfBirthValidator()
        {
            RuleFor(p => p.Date).LessThan(DateTime.Now).WithMessage("Doğum tarihi geçerli bir tarih olmalıdır.");
        }
    }
}
