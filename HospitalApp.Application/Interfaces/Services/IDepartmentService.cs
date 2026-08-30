using HospitalApp.Application.Common;
using HospitalApp.Application.DTOs.Department;
using HospitalApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Application.Interfaces.Services
{
    public interface IDepartmentService
    {
        public Task<ResultBase<Department>> GetAllDepartmentsAsync();
        public Task<ResultBase<DepartmentListDto>> GetAllDepartmentDtosAsync();
        public Task<ResultBase> CreateDepartmentAsync(CreateDepartmentDto createDepartmentDto);
        public Task<ResultBase> UpdateDepartmentAsync(Guid id, CreateDepartmentDto updateDepartmentDto);
        public Task<ResultBase> DeleteDepartmentAsync(Guid id);
    }
}
