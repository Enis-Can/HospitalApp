using HospitalApp.Application.Common;
using HospitalApp.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Application.Interfaces
{
    public interface IAuthService
    {
        public Task<AuthenticationResult> RegisterPatientAsync(RegisterPatientDTO registerPatientDTO);
        public Task<AuthenticationResult> LoginAsync(LoginDTO loginDTO);

    }
}
