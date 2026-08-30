using HospitalApp.Application.DTOs.Department;
using HospitalApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Application.Interfaces.Repositories
{
    public interface IDepartmentRepository : IRepository<Department>
    {
        public Task<List<DepartmentListDto>> GetAllDepartmentDtosAsync();
    }
}
