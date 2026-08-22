using HospitalApp.Application.Common;
using HospitalApp.Application.DTOs;
using HospitalApp.Application.Interfaces;
using HospitalApp.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Infrastructure.Identity
{
    public class AuthService(UserManager<ApplicationUser> userManager,SignInManager<ApplicationUser> signInManager,IPatientRepository patientRepository) : IAuthService
    {
        private readonly UserManager<ApplicationUser> UserManager = userManager;
        private readonly SignInManager<ApplicationUser> SignInManager = signInManager;
        private readonly IPatientRepository PatientRepository = patientRepository;

        public async Task<AuthenticationResult> LoginAsync(LoginDTO loginDTO)
        {
            var result = await SignInManager.PasswordSignInAsync(loginDTO.Email, loginDTO.Password, false, false);
            if(!result.Succeeded)
                return new AuthenticationResult { IsSuccess = false, Errors = new List<string>() { "E-posta ya da parola hatalı." } };

            var user = await UserManager.FindByEmailAsync(loginDTO.Email);
            var roles = await UserManager.GetRolesAsync(user);
            return new AuthenticationResult { IsSuccess = true, UserID = user.Id, Role = roles.FirstOrDefault() };
        }

        public async Task<AuthenticationResult> RegisterPatientAsync(RegisterPatientDTO registerPatientDTO)
        {
            var user = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                Email = registerPatientDTO.Email,
                UserName = registerPatientDTO.Email,
            };
            var result = await UserManager.CreateAsync(user, registerPatientDTO.Password);
            if (!result.Succeeded)
                return new AuthenticationResult { IsSuccess = false, Errors = result.Errors.Select(e => e.Description).ToList() };

            await UserManager.AddToRoleAsync(user, "Patient");
            var patient = new Patient
            {
                UserID = user.Id,
                FullName = registerPatientDTO.FullName,
                DateOfBirth = registerPatientDTO.DateOfBirth
            };
            await PatientRepository.AddAsync(patient);
            await PatientRepository.SaveChangesAsync();
            return new AuthenticationResult { IsSuccess = true, UserID = user.Id, Role = "Patient" };
        }
    }
}
