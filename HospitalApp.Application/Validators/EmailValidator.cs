using FluentValidation;
using HospitalApp.Application.DTOs.Validator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Application.Validators
{
    public class EmailValidator : AbstractValidator<EmailDto>
    {
        public EmailValidator()
        {
            RuleFor(p => p.Email).EmailAddress().WithMessage("Lütfen geçerli bir e-posta adresi giriniz.");
        }
        
    }
}
