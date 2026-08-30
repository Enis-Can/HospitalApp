using FluentValidation;
using HospitalApp.Application.DTOs.Patient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Application.Validators
{
    public class RegisterPatientValidator : PasswordValidatorBase<RegisterPatientDto>
    {
        public RegisterPatientValidator()
        {
            RuleFor(p => p.Password).NotEmpty().WithMessage("Parola boş bırakılamaz.");
            RuleFor(p => p.Password).MinimumLength(8).WithMessage("Parola en az 8 karakter olmalıdır.");
            RuleFor(p => p.Password).MaximumLength(20).WithMessage("Parola 20 karakterden fazla olamaz.");
            RuleFor(p => p.Password).Must(ContainsLowercase).WithMessage("Parola en az bir küçük harf içermelidir.");
            RuleFor(p => p.Password).Must(ContainsUppercase).WithMessage("Parola en az bir büyük harf içermelidir.");
            RuleFor(p => p.Password).Must(ContainsDigit).WithMessage("Parola en az bir rakam içermelidir.");
            RuleFor(p => p.Password).Must(ContainsSpecial).WithMessage("Parola en az bir özel karakter içermelidir.");
            RuleFor(p => p.Email).EmailAddress().WithMessage("Lütfen geçerli bir e-posta adresi giriniz.");
            RuleFor(p => p.FullName).NotEmpty().WithMessage("Ad soyad alanı boş bırakılamaz.");
            RuleFor(p => p.FullName).MaximumLength(100).WithMessage("Ad soyad en fazla 100 karakter olabilir.");
            RuleFor(p => p.DateOfBirth).LessThan(DateTime.Now).WithMessage("Doğum tarihi geçerli bir tarih olmalıdır.");
            RuleFor(p => p.PhoneNumber).MaximumLength(15).WithMessage("Telefon numarası 15 karakterden fazla olamaz.");
        }
    }
}
