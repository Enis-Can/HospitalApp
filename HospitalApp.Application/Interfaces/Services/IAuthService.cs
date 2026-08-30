using HospitalApp.Application.Common;
using HospitalApp.Application.DTOs;
using HospitalApp.Application.DTOs.Doctor;
using HospitalApp.Application.DTOs.Manager;
using HospitalApp.Application.DTOs.Patient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Application.Interfaces.Services
{
    public interface IAuthService
    {
        public Task<AuthenticationResult> RegisterPatientAsync(RegisterPatientDto registerPatientDto);
        public Task<AuthenticationResult> LoginAsync(LoginDto loginDTO);
        public Task LogoutAsync();
        public Task<AuthenticationResult> CreateDoctorAsync(CreateDoctorDto createDoctorDto);
        public Task<AuthenticationResult> CreateManagerAsync(CreateManagerDto createManagerDto);
        public Task<AuthenticationResult> UpdateDoctorAsync(Guid doctorId, CreateDoctorDto createDoctorDto);
        public Task<AuthenticationResult> DeleteDoctorAsync(Guid doctorId);
        public Task<AuthenticationResult> UpdatePatientAsync(Guid patientId, RegisterPatientDto updatePatientDto);
        public Task<AuthenticationResult> DeletePatientAsync(Guid patientId);
        public Task<AuthenticationResult> UpdateManagerAsync(Guid managerId, CreateManagerDto updateManagerDto);
        public Task<AuthenticationResult> DeleteManagerAsync(Guid managerId);

    }
}
