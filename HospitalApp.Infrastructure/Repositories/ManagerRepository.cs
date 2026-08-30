using HospitalApp.Application.DTOs.Manager;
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
    public class ManagerRepository : RepositoryBase<Manager>, IManagerRepository
    {
        public ManagerRepository(SQLContext context) : base(context) { }
        public async Task<Manager?> GetByUserIdAsync(Guid userId) => await _context.Set<Manager>().FirstOrDefaultAsync(p => p.UserId == userId);
        public async Task<List<ManagerListDto>> GetAllManagerDtosAsync()
            => await _context.Set<Manager>()
            .Select(m => new ManagerListDto 
            { 
                Id = m.Id, 
                Name = m.FullName, 
                HospitalName = m.Hospital.Name 
            }).ToListAsync();
        public async Task<ManagerEditDto?> GetManagerEditDtoAsync(Guid id)
            => await (from m in _context.Set<Manager>()
                      join u in _context.Users on m.UserId equals u.Id
                      where m.Id == id
                      select new ManagerEditDto { Id = m.Id, Email = u.Email, FullName = m.FullName, HospitalId = m.HospitalId })
               .FirstOrDefaultAsync();
    }
}
