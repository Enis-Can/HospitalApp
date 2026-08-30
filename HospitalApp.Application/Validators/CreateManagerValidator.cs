using FluentValidation;
using HospitalApp.Application.DTOs.Manager;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Application.Validators
{
    public class CreateManagerValidator : PasswordValidatorBase<CreateManagerDto>
    {
        public CreateManagerValidator()
        {
            RuleFor(p => p.Password).NotEmpty().WithMessage("Parola boş bırakılamaz.");
            RuleFor(p => p.Password).MinimumLength(8).WithMessage("Parola en az 8 karakter olmalıdır.");
            RuleFor(p => p.Password).MaximumLength(20).WithMessage("Parola 20 karakterden fazla olamaz.");
            RuleFor(p => p.Password).Must(ContainsLowercase).WithMessage("Parola en az bir küçük harf içermelidir.");
            RuleFor(p => p.Password).Must(ContainsUppercase).WithMessage("Parola en az bir büyük harf içermelidir.");
            RuleFor(p => p.Password).Must(ContainsDigit).WithMessage("Parola en az bir rakam içermelidir.");
            RuleFor(p => p.Password).Must(ContainsSpecial).WithMessage("Parola en az bir özel karakter içermelidir.");
            RuleFor(p => p.Email).EmailAddress().WithMessage("Lütfen geçerli bir e-posta adresi giriniz.");
            RuleFor(p => p.Name).NotEmpty().WithMessage("İsim alanı boş bırakılamaz.");
        }
    }
}
