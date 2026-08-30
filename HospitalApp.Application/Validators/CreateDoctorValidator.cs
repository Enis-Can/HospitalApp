using FluentValidation;
using HospitalApp.Application.DTOs.Doctor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Application.Validators
{
    public class CreateDoctorValidator : PasswordValidatorBase<CreateDoctorDto>
    {
        public CreateDoctorValidator()
        {
            RuleFor(d => d.Password).NotEmpty().WithMessage("Parola boş bırakılamaz.");
            RuleFor(d => d.Password).MinimumLength(8).WithMessage("Parola en az 8 karakter olmalıdır.");
            RuleFor(d => d.Password).MaximumLength(20).WithMessage("Parola 20 karakterden fazla olamaz.");
            RuleFor(d => d.Password).Must(ContainsLowercase).WithMessage("Parola en az bir küçük harf içermelidir.");
            RuleFor(d => d.Password).Must(ContainsUppercase).WithMessage("Parola en az bir büyük harf içermelidir.");
            RuleFor(d => d.Password).Must(ContainsDigit).WithMessage("Parola en az bir rakam içermelidir.");
            RuleFor(d => d.Password).Must(ContainsSpecial).WithMessage("Parola en az bir özel karakter içermelidir.");
            RuleFor(d => d.Email).EmailAddress().WithMessage("Lütfen geçerli bir e-posta adresi giriniz.");
            RuleFor(d => d.Name).NotEmpty().WithMessage("İsim alanı boş bırakılamaz.");
            RuleFor(d => d.DepartmentId).NotEmpty().WithMessage("Departman seçimi boş bırakılamaz.");
            RuleFor(d => d.HospitalId).NotEmpty().WithMessage("Hastane seçimi boş bırakılamaz.");
        }
    }
}
