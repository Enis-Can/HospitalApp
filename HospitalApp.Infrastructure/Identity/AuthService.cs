using FluentValidation;
using HospitalApp.Application.Common;
using HospitalApp.Application.DTOs;
using HospitalApp.Application.DTOs.Doctor;
using HospitalApp.Application.DTOs.Manager;
using HospitalApp.Application.DTOs.Patient;
using HospitalApp.Application.DTOs.Validator;
using HospitalApp.Application.Interfaces.Repositories;
using HospitalApp.Application.Interfaces.Services;
using HospitalApp.Domain.Entities;
using HospitalApp.Infrastructure.Repositories;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Infrastructure.Identity
{
    public class AuthService(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IPatientRepository patientRepository, 
        IValidator<RegisterPatientDto> patientValidator,
        IValidator<CreateDoctorDto> doctorValidator,
        IValidator<CreateManagerDto> managerValidator,
        IValidator<PasswordDto> passwordValidator,
        IValidator<EmailDto> emailValidator,
        IValidator<FullNameDto> fullNameValidator,
        IValidator<DateOfBirthDto> dateOfBirthValidator,
        IHospitalRepository hospitalRepository,
        IDoctorRepository doctorRepository,
        IManagerRepository managerRepository) : IAuthService
    {
        

        public async Task<AuthenticationResult> LoginAsync(LoginDto loginDTO)
        {
            var result = await signInManager.PasswordSignInAsync(loginDTO.Email, loginDTO.Password, false, false);
            if(!result.Succeeded)
                return new AuthenticationResult { IsSuccess = false, Errors = new List<string>() { "E-posta ya da parola hatalı." } };

            var user = await userManager.FindByEmailAsync(loginDTO.Email);
            var roles = await userManager.GetRolesAsync(user);
            return new AuthenticationResult { IsSuccess = true, UserId = user.Id, Role = roles.FirstOrDefault() };
        }

        public async Task LogoutAsync()
            => await signInManager.SignOutAsync();

        public async Task<AuthenticationResult> RegisterPatientAsync(RegisterPatientDto registerPatientDTO)
        {
            var validation = await patientValidator.ValidateAsync(registerPatientDTO);
            if (!validation.IsValid)
                return new AuthenticationResult
                {
                    IsSuccess = false,
                    Errors = validation.Errors.Select(e => e.ErrorMessage).ToList()
                };
            var user = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                Email = registerPatientDTO.Email,
                UserName = registerPatientDTO.Email,
                PhoneNumber = registerPatientDTO.PhoneNumber
            };
            var result = await userManager.CreateAsync(user, registerPatientDTO.Password);
            if (!result.Succeeded)
                return new AuthenticationResult { IsSuccess = false, Errors = result.Errors.Select(e => e.Description).ToList() };

            await userManager.AddToRoleAsync(user, "Patient");
            var patient = new Patient
            {
                UserId = user.Id,
                FullName = registerPatientDTO.FullName,
                DateOfBirth = registerPatientDTO.DateOfBirth
            };
            await patientRepository.AddAsync(patient);
            await patientRepository.SaveChangesAsync();
            return new AuthenticationResult { IsSuccess = true, UserId = user.Id, Role = "Patient" };
        }
        
        public async Task<AuthenticationResult> CreateDoctorAsync(CreateDoctorDto createDoctorDto)
        {
            var validation = await doctorValidator.ValidateAsync(createDoctorDto);
            if (!validation.IsValid)
                return new AuthenticationResult
                {
                    IsSuccess = false,
                    Errors = validation.Errors.Select(e => e.ErrorMessage).ToList()
                };
            if (!await hospitalRepository.HasDepartmentAsync(createDoctorDto.HospitalId, createDoctorDto.DepartmentId))
                return new AuthenticationResult
                {
                    IsSuccess = false,
                    Errors = new() { "Hastane bu bölümü sunmamaktadır." }
                };
            var user = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                Email = createDoctorDto.Email,
                UserName = createDoctorDto.Email
            };
            var result = await userManager.CreateAsync(user, createDoctorDto.Password);
            if(!result.Succeeded)
                return new AuthenticationResult { IsSuccess = false, Errors = result.Errors.Select(e => e.Description).ToList() };
            try
            {
                await userManager.AddToRoleAsync(user, "Doctor");
                var doctor = new Doctor { UserId = user.Id, FullName = createDoctorDto.Name, HospitalId = createDoctorDto.HospitalId, DepartmentId = createDoctorDto.DepartmentId };
                await doctorRepository.AddAsync(doctor);
                await doctorRepository.SaveChangesAsync();
            }
            catch
            {
                await userManager.DeleteAsync(user);
                return new AuthenticationResult { IsSuccess = false, Errors = new() { "Kullanıcı eklenirken bir sorun oluştu." } };
            }
            return new AuthenticationResult { IsSuccess = true, UserId = user.Id, Role = "Doctor" };
        }

        public async Task<AuthenticationResult> CreateManagerAsync(CreateManagerDto createManagerDto)
        {
            var validation = managerValidator.Validate(createManagerDto);
            if (!validation.IsValid)
                return new AuthenticationResult { IsSuccess = false, Errors = validation.Errors.Select(e => e.ErrorMessage).ToList() };
            var user = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                Email = createManagerDto.Email,
                UserName = createManagerDto.Email,
            };
            var result = await userManager.CreateAsync(user, createManagerDto.Password);
            if (!result.Succeeded)
                return new AuthenticationResult { IsSuccess = false, Errors = result.Errors.Select(e => e.Description).ToList() };
            try
            {
                await userManager.AddToRoleAsync(user, "Manager");
                var manager = new Manager { UserId = user.Id, FullName = createManagerDto.Name, HospitalId = createManagerDto.HospitalId };
                await managerRepository.AddAsync(manager);
                await managerRepository.SaveChangesAsync();
            }
            catch
            {
                await userManager.DeleteAsync(user);
                return new AuthenticationResult { IsSuccess = false, Errors = new() { "Kullanıcı eklenirken bir sorun oluştu." } };
            }
            return new AuthenticationResult { IsSuccess = true, UserId = user.Id, Role = "Manager" };
        }

        public async Task<List<string>> UpdateCredentialsAsync(ApplicationUser user, string? newEmail, string? newPassword, string? newPhoneNumber = null)
        {
            var errors = new List<string>();
            if (newEmail is not null && !string.Equals(user.Email, newEmail, StringComparison.OrdinalIgnoreCase))
            {
                var emailResult = await userManager.SetEmailAsync(user, newEmail);
                if (!emailResult.Succeeded) { errors.AddRange(emailResult.Errors.Select(e => e.Description)); return errors; }

                var usernameResult = await userManager.SetUserNameAsync(user, newEmail); // keep UserName in sync — login uses this, not Email directly
                if (!usernameResult.Succeeded) errors.AddRange(usernameResult.Errors.Select(e => e.Description));
            }
            if (!string.IsNullOrWhiteSpace(newPassword))
            {
                var token = await userManager.GeneratePasswordResetTokenAsync(user); // admin reset — no current password needed, unlike ChangePasswordAsync
                var pwResult = await userManager.ResetPasswordAsync(user, token, newPassword);
                if (!pwResult.Succeeded) errors.AddRange(pwResult.Errors.Select(e => e.Description));
            }

            if (newPhoneNumber != null && user.PhoneNumber != newPhoneNumber)
                await userManager.SetPhoneNumberAsync(user, newPhoneNumber);

            return errors;
        }
        public async Task<AuthenticationResult> UpdateDoctorAsync(Guid doctorId, CreateDoctorDto createDoctorDto)
        {
            var doctor = await doctorRepository.GetByIdAsync(doctorId);
            if (doctor is null)
                return new AuthenticationResult { IsSuccess = false, Errors = new() { "Doktor bulunamadı." } };

            if (!await hospitalRepository.HasDepartmentAsync(createDoctorDto.HospitalId, createDoctorDto.DepartmentId))
                return new AuthenticationResult { IsSuccess = false, Errors = new() { "Hastane bu bölümü sunmamaktadır." } };

            var user = await userManager.FindByIdAsync(doctor.UserId.ToString());
            if (user is null)
                return new AuthenticationResult { IsSuccess = false, Errors = new() { "Kullanıcı(doktor) hesabı bulunamadı." } };

            var credentialErrors = await UpdateCredentialsAsync(user, createDoctorDto.Email, createDoctorDto.Password);
            if (credentialErrors.Any())
                return new AuthenticationResult { IsSuccess = false, Errors = credentialErrors };

            if(createDoctorDto.Name is not null) doctor.FullName = createDoctorDto.Name;
            doctor.DepartmentId = createDoctorDto.DepartmentId;
            doctor.HospitalId = createDoctorDto.HospitalId;
            doctorRepository.Update(doctor);
            await doctorRepository.SaveChangesAsync();

            return new AuthenticationResult { IsSuccess = true };
        }
        public async Task<AuthenticationResult> DeleteDoctorAsync(Guid doctorId)
        {
            var doctor = await doctorRepository.GetByIdAsync(doctorId);
            if (doctor is null)
                return new AuthenticationResult { IsSuccess = false, Errors = new() { "Doktor bulunamadı." } };
            doctorRepository.Delete(doctor);
            if (!await doctorRepository.SaveChangesAsync())
                return new AuthenticationResult { IsSuccess = false, Errors = new() { "Bu doktorun randevuları olduğu için silinemez." } };

            var user = await userManager.FindByIdAsync(doctor.UserId.ToString());
            if (user != null) await userManager.DeleteAsync(user);

            return new AuthenticationResult { IsSuccess = true };
        }
        public async Task<AuthenticationResult> UpdatePatientAsync(Guid patientId, RegisterPatientDto updatePatientDto)
        {
            DateOfBirthDto dateOfBirth = new() { Date = updatePatientDto.DateOfBirth };
            var birthValidation = dateOfBirthValidator.Validate(dateOfBirth);
            if(!birthValidation.IsValid)
                return new AuthenticationResult { IsSuccess = false, Errors = birthValidation.Errors.Select(e=>e.ErrorMessage).ToList() };

            var patient = await patientRepository.GetByIdAsync(patientId);
            if (patient is null)
                return new AuthenticationResult { IsSuccess = false, Errors = new() { "Hasta bulunamadı." } };

            var user = await userManager.FindByIdAsync(patient.UserId.ToString());
            if (user is null)
                return new AuthenticationResult { IsSuccess = false, Errors = new() { "Kullanıcı hesabı bulunamadı." } };

            var credentialErrors = await UpdateCredentialsAsync(user, updatePatientDto.Email, updatePatientDto.Password, updatePatientDto.PhoneNumber);
            if (credentialErrors.Any())
                return new AuthenticationResult { IsSuccess = false, Errors = credentialErrors };

            patient.FullName = updatePatientDto.FullName;
            patient.DateOfBirth = updatePatientDto.DateOfBirth;
            patientRepository.Update(patient);
            await patientRepository.SaveChangesAsync();

            return new AuthenticationResult { IsSuccess = true };
        }
        public async Task<AuthenticationResult> DeletePatientAsync(Guid patientId)
        {
            var patient = await patientRepository.GetByIdAsync(patientId);
            if (patient is null)
                return new AuthenticationResult { IsSuccess = false, Errors = new() { "Hasta bulunamadı." } };
            patientRepository.Delete(patient);
            if (!await doctorRepository.SaveChangesAsync())
                return new AuthenticationResult { IsSuccess = false, Errors = new() { "Bu hastanın randevuları olduğu için silinemez." } };

            var user = await userManager.FindByIdAsync(patient.UserId.ToString());
            if (user != null) await userManager.DeleteAsync(user);

            return new AuthenticationResult { IsSuccess = true };
        }
        public async Task<AuthenticationResult> UpdateManagerAsync(Guid managerId, CreateManagerDto updateManagerDto)
        {
            var manager = await managerRepository.GetByIdAsync(managerId);
            if (manager is null)
                return new AuthenticationResult { IsSuccess = false, Errors = new() { "Yönetici bulunamadı." } };

            var user = await userManager.FindByIdAsync(manager.UserId.ToString());
            if (user is null)
                return new AuthenticationResult { IsSuccess = false, Errors = new() { "Kullanıcı hesabı bulunamadı." } };

            var credentialErrors = await UpdateCredentialsAsync(user, updateManagerDto.Email, updateManagerDto.Password);
            if (credentialErrors.Any())
                return new AuthenticationResult { IsSuccess = false, Errors = credentialErrors };

            manager.FullName = updateManagerDto.Name;
            manager.HospitalId = updateManagerDto.HospitalId;
            managerRepository.Update(manager);
            await managerRepository.SaveChangesAsync();

            return new AuthenticationResult { IsSuccess = true };
        }
        public async Task<AuthenticationResult> DeleteManagerAsync(Guid managerId)
        {
            var manager = await managerRepository.GetByIdAsync(managerId);
            if (manager is null)
                return new AuthenticationResult { IsSuccess = false, Errors = new() { "Yönetici bulunamadı." } };
            managerRepository.Delete(manager);
            if (!await doctorRepository.SaveChangesAsync())
                return new AuthenticationResult { IsSuccess = false, Errors = new() { "Yönetici silinirken bir hata yaşandı." } };

            var user = await userManager.FindByIdAsync(manager.UserId.ToString());
            if (user != null) await userManager.DeleteAsync(user);

            return new AuthenticationResult { IsSuccess = true };
        }

    }
}
