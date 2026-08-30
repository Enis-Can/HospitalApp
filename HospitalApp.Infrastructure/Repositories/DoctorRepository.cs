using HospitalApp.Application.DTOs.Doctor;
using HospitalApp.Application.Interfaces.Repositories;
using HospitalApp.Domain.Entities;
using HospitalApp.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Infrastructure.Repositories
{
    public class DoctorRepository : RepositoryBase<Doctor>, IDoctorRepository
    {
        public DoctorRepository(SQLContext context) : base(context) { }
        public async Task<Doctor?> GetByUserIdAsync(Guid userID) => await _context.Set<Doctor>().Include(d=>d.Department).FirstOrDefaultAsync(d => d.UserId == userID);
        public async Task<List<DoctorListDto>> SearchDoctorDtosAsync(Expression<Func<Doctor, bool>> expression)
            => await _context.Set<Doctor>()
                .Where(expression)
                .Select(d => new DoctorListDto
                {
                    Id = d.Id,
                    Name = d.FullName,
                    HospitalId = d.HospitalId,
                    HospitalName = d.Hospital.Name,
                    DepartmentName = d.Department.Name
                }).ToListAsync();
        public async Task<DoctorEditDto?> GetDoctorEditDtoAsync(Guid id)
            => await (from d in _context.Set<Doctor>()
                      join u in _context.Users on d.UserId equals u.Id
                      where d.Id == id
                      select new DoctorEditDto { Id = d.Id, Email = u.Email, FullName = d.FullName, DepartmentId = d.DepartmentId, HospitalId = d.HospitalId })
               .FirstOrDefaultAsync();
    }
}
