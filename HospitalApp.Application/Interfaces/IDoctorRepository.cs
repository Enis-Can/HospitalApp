using HospitalApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Application.Interfaces
{
    public interface IDoctorRepository : IRepository<Doctor>
    {
        public Task<Doctor?> GetByUserID(Guid userID);
    }
}
