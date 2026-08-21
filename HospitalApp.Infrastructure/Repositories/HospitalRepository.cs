using HospitalApp.Application.Interfaces;
using HospitalApp.Domain.Entities;
using HospitalApp.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Infrastructure.Repositories
{
    public class HospitalRepository : RepositoryBase<Hospital>, IHospitalRepository
    {
        public HospitalRepository(SQLContext _context) : base(_context) { }
    }
}
