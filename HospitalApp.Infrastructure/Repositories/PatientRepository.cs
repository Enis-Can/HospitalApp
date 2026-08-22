using HospitalApp.Application.Interfaces;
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
        public async Task<Patient?> GetByUserIdAsync(Guid userId) => await Context.Set<Patient>().FirstOrDefaultAsync(p => p.UserID == userId);
    }
}
