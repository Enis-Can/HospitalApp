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
    public class DoctorRepository : RepositoryBase<Doctor>, IDoctorRepository
    {
        public DoctorRepository(SQLContext _context) : base(_context) { }
        public async Task<Doctor?> GetByUserID(Guid userID) => await Context.Set<Doctor>().FirstOrDefaultAsync(d => d.UserID == userID);
    }
}
