using HospitalApp.Application.Common;
using HospitalApp.Application.DTOs.Doctor;
using HospitalApp.Application.Interfaces.Repositories;
using HospitalApp.Application.Interfaces.Services;
using HospitalApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Application.Services
{
    public class DoctorService(IDoctorRepository doctorRepository) : IDoctorService
    {
        public async Task<ResultBase<Doctor>> ListDoctorsByCityAsync(Guid cityId, Guid departmentId)
        {
            var doctors = await doctorRepository.GetAllAsync(d=>d.DepartmentId == departmentId && d.Hospital.District.CityId == cityId);
            return ResultBase<Doctor>.FromResults(doctors);
        }

        public async Task<ResultBase<Doctor>> ListDoctorsByDistrictAsync(Guid districtId, Guid departmentId)
        {
            var doctors = await doctorRepository.GetAllAsync(d => d.DepartmentId == departmentId && d.Hospital.DistrictId == districtId);
            return ResultBase<Doctor>.FromResults(doctors);
        }

        public async Task<ResultBase<Doctor>> ListDoctorsByHospitalAsync(Guid hospitalId, Guid departmentId)
        {
            var doctors = await doctorRepository.GetAllAsync(d => d.DepartmentId == departmentId && d.HospitalId == hospitalId);
            return ResultBase<Doctor>.FromResults(doctors);
        }
        public async Task<ResultBase<DoctorListDto>> SearchDoctorsAsync(DoctorSearchDto search)
        {
            Expression<Func<Doctor, bool>> expression;

            if (search.DoctorId.HasValue)
                expression = d => d.Id == search.DoctorId.Value;
            else if (search.HospitalId.HasValue && search.DepartmentId.HasValue)
                expression = d => d.HospitalId == search.HospitalId.Value && d.DepartmentId == search.DepartmentId;
            else if (search.HospitalId.HasValue)
                expression = d => d.HospitalId == search.HospitalId.Value;
            else if (search.DistrictId.HasValue)
                expression = d => d.Hospital.DistrictId == search.DistrictId.Value && d.DepartmentId == search.DepartmentId;
            else
                expression = d => d.Hospital.District.CityId == search.CityId && d.DepartmentId == search.DepartmentId;

            var doctors = await doctorRepository.SearchDoctorDtosAsync(expression);
            return ResultBase<DoctorListDto>.FromResults(doctors);
        }

        public async Task<ResultBase<DoctorListDto>> GetAllDoctorDtosAsync(Guid? hospitalId = null)
        {
            var doctors = await doctorRepository.SearchDoctorDtosAsync( 
                hospitalId.HasValue ? (d => d.HospitalId == hospitalId.Value) : (d => true));
            return ResultBase<DoctorListDto>.FromResults(doctors);
        }

        public Task<DoctorEditDto?> GetDoctorEditDtoAsync(Guid id) 
            => doctorRepository.GetDoctorEditDtoAsync(id);
    }
}
