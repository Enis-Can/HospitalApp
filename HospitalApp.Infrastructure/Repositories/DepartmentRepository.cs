using HospitalApp.Application.DTOs.Department;
using HospitalApp.Application.Interfaces.Repositories;
using HospitalApp.Domain.Entities;
using HospitalApp.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Infrastructure.Repositories
{
    public class DepartmentRepository : RepositoryBase<Department>, IDepartmentRepository
    {
        public DepartmentRepository(SQLContext context) : base(context) { }
        public async Task<List<DepartmentListDto>> GetAllDepartmentDtosAsync()
            => await _context.Set<Department>().Select(d => new DepartmentListDto
            {
                Id = d.Id,
                Name = d.Name,
                HospitalCount = d.Hospitals.Count
            }).ToListAsync();
    }
}
