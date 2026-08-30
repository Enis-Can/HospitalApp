using HospitalApp.Application.Common;
using HospitalApp.Application.DTOs.Doctor;
using HospitalApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Application.Interfaces.Services
{
    public interface IDoctorService
    {
        public Task<ResultBase<Doctor>> ListDoctorsByCityAsync(Guid cityId,Guid departmentId);
        public Task<ResultBase<Doctor>> ListDoctorsByDistrictAsync(Guid districtId, Guid departmentId);
        public Task<ResultBase<Doctor>> ListDoctorsByHospitalAsync(Guid hospitalId, Guid departmentId);
        public Task<ResultBase<DoctorListDto>> SearchDoctorsAsync(DoctorSearchDto search);
        public Task<ResultBase<DoctorListDto>> GetAllDoctorDtosAsync(Guid? hospitalId = null);
        public Task<DoctorEditDto?> GetDoctorEditDtoAsync(Guid id);
    }
}
