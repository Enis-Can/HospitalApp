using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Application.Validators
{
    public class PasswordValidatorBase<T> : AbstractValidator<T>
    {
        protected bool ContainsUppercase(string password) => !String.IsNullOrEmpty(password) && password.Any(char.IsUpper);
        protected bool ContainsLowercase(string password) => !String.IsNullOrEmpty(password) && password.Any(char.IsLower);
        protected bool ContainsDigit(string password) => !String.IsNullOrEmpty(password) && password.Any(char.IsDigit);
        protected bool ContainsSpecial(string password)
        {
            if (!String.IsNullOrEmpty(password))
            {
                string specialCharacters = "!@#$%^&*()_+-=[]{}|;':\",./<>?";
                foreach (char c in specialCharacters)
                {
                    if (password.Contains(c))
                        return true;
                }
            }
            return false;
        }
    }
}
