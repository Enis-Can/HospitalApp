using HospitalApp.Application.Common;
using HospitalApp.Application.DTOs.Patient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Application.Interfaces.Services
{
    public interface IPatientService
    {
        public Task<ResultBase<PatientListDto>> GetAllPatientDtosAsync();
        public Task<PatientEditDto?> GetPatientEditDtoAsync(Guid id);
    }
}
