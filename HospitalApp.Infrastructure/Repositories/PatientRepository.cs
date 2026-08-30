using HospitalApp.Application.DTOs.Patient;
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
    public class PatientRepository : RepositoryBase<Patient>, IPatientRepository
    {
        public PatientRepository(SQLContext _context) : base(_context) { }
        public async Task<Patient?> GetByUserIdAsync(Guid userId) => await _context.Set<Patient>().FirstOrDefaultAsync(p => p.UserId == userId);
        public async Task<List<PatientListDto>> GetAllPatientDtosAsync()
            => await (from p in _context.Set<Patient>()
                      join u in _context.Users on p.UserId equals u.Id
                      select new PatientListDto { Id = p.Id, Name = p.FullName, DateOfBirth = p.DateOfBirth, Email = u.Email })
                    .ToListAsync();
        public async Task<PatientEditDto?> GetPatientEditDtoAsync(Guid id)
            => await (from d in _context.Set<Patient>()
                      join u in _context.Users on d.UserId equals u.Id
                      where d.Id == id
                      select new PatientEditDto { Id = d.Id, Email = u.Email, FullName = d.FullName, DateOfBirth = d.DateOfBirth , PhoneNumber = u.PhoneNumber })
               .FirstOrDefaultAsync();
    }
}
