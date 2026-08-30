using HospitalApp.Application.DTOs.Hospital;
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
    public class HospitalRepository : RepositoryBase<Hospital>, IHospitalRepository
    {
        public HospitalRepository(SQLContext context) : base(context) { }
        public async Task<bool> HasDepartmentAsync(Guid hospitalId, Guid departmentId)
            => await _context.Set<Hospital>().AnyAsync(h => h.Id == hospitalId && h.Departments.Any(d => d.Id == departmentId));
        public async Task<List<HospitalListDto>> GetAllHospitalDtosAsync(Guid? districtId = null, Guid? cityId = null, Guid? departmentId = null)
        {
            var query = _context.Set<Hospital>().AsQueryable();
            if (districtId.HasValue) query = query.Where(h => h.DistrictId == districtId.Value);
            else if (cityId.HasValue) query = query.Where(h => h.District.CityId == cityId.Value);
            if (departmentId.HasValue) query = query.Where(h => h.Departments.Any(d => d.Id == departmentId.Value));

            return await query.Select(h => new HospitalListDto { Id = h.Id, Name = h.Name, DistrictName = h.District.Name, CityName = h.District.City.Name }).ToListAsync();
        }
        public async Task<Hospital?> GetWithDepartmentsAsync(Guid id)
            => await _context.Set<Hospital>().Include(h => h.Departments).FirstOrDefaultAsync(h => h.Id == id);
        public async Task<HospitalListDto?> GetDtoWithDepartmentsAsync(Guid id)
        {
            var hospital = await _context.Set<Hospital>().Include(h => h.Departments).Include(h=>h.District).Include(h=>h.District.City).FirstOrDefaultAsync(h => h.Id == id);
            if (hospital is not null)
            { 
                HospitalListDto hospitalListDto = new()
                {
                    Id = hospital.Id,
                    Name = hospital.Name,
                    CityName = hospital.District.City.Name,
                    DistrictName = hospital.District.Name,
                    Departments = hospital.Departments.Select(d => new DepartmentListDto { Id = d.Id, Name = d.Name }).ToList()
                };
                return hospitalListDto;
            }
            else return new();
            
        }
    }
}
