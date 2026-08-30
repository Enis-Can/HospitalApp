using HospitalApp.Application.DTOs.Hospital;
using HospitalApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Application.Interfaces.Repositories
{
    public interface IHospitalRepository : IRepository<Hospital>
    {
        public Task<bool> HasDepartmentAsync(Guid hospitalId, Guid departmentId);
        public Task<List<HospitalListDto>> GetAllHospitalDtosAsync(Guid? districtId = null, Guid? cityId = null, Guid? departmentId = null);
        public Task<HospitalListDto?> GetDtoWithDepartmentsAsync(Guid id);
        public Task<Hospital?> GetWithDepartmentsAsync(Guid id);
    }
}
