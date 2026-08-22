using HospitalApp.Application.Common;
using HospitalApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Application.Interfaces
{
    public interface IDoctorService
    {
        public Task<ResultBase<Doctor>> ListDoctorsByCityAsync(string city,Guid departmentID);
        public Task<ResultBase<Doctor>> ListDoctorsByDistrictAsync(string district, Guid departmentID);
        public Task<ResultBase<Doctor>> ListDoctorsByHospitalAsync(Guid hospitalID, Guid departmentID);
    }
}
