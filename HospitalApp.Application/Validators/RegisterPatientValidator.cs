using FluentValidation;
using HospitalApp.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Application.Validators
{
    public class RegisterPatientValidator : AbstractValidator<RegisterPatientDTO>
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
            RuleFor(p => p.FullName).NotNull().WithMessage("İsim alanı boş bırakılamaz.");
        }

        private bool ContainsUppercase(string password) => !String.IsNullOrEmpty(password) && password.Any(char.IsUpper);
        private bool ContainsLowercase(string password) => !String.IsNullOrEmpty(password) && password.Any(char.IsLower);
        private bool ContainsDigit(string password) => !String.IsNullOrEmpty(password) && password.Any(char.IsDigit);
        private bool ContainsSpecial(string password)
        {
            if (!String.IsNullOrEmpty(password))
            {
                string specialCharacters = "!@#$%^&*()_+-=[]{}|;':\",./<>?";
                foreach(char c in specialCharacters)
                {
                    if (password.Contains(c))
                        return true;
                }
            }
            return false;
        }
    }
}
