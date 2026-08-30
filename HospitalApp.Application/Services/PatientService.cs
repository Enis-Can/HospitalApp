using HospitalApp.Application.Common;
using HospitalApp.Application.DTOs.Patient;
using HospitalApp.Application.Interfaces.Repositories;
using HospitalApp.Application.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Application.Services
{
    public class PatientService(IPatientRepository patientRepository) : IPatientService
    {
        public async Task<ResultBase<PatientListDto>> GetAllPatientDtosAsync()
            => ResultBase<PatientListDto>.FromResults(await patientRepository.GetAllPatientDtosAsync());
        public async Task<PatientEditDto?> GetPatientEditDtoAsync(Guid id) 
            => await patientRepository.GetPatientEditDtoAsync(id);
    }
}
