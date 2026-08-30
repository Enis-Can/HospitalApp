using HospitalApp.Application.DTOs.Patient;
using HospitalApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Application.Interfaces.Repositories
{
    public interface IPatientRepository : IRepository<Patient>
    {
        public Task<Patient?> GetByUserIdAsync(Guid userId);
        public Task<List<PatientListDto>> GetAllPatientDtosAsync();
        public Task<PatientEditDto?> GetPatientEditDtoAsync(Guid id);
    }
}
