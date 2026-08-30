using HospitalApp.Application.DTOs.Doctor;
using HospitalApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Application.Interfaces.Repositories
{
    public interface IDoctorRepository : IRepository<Doctor>
    {
        public Task<Doctor?> GetByUserIdAsync(Guid userID);
        public Task<List<DoctorListDto>> SearchDoctorDtosAsync(Expression<Func<Doctor, bool>> expression);
        public Task<DoctorEditDto?> GetDoctorEditDtoAsync(Guid id);
    }
}
