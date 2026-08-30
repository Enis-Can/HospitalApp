using HospitalApp.Application.Common;
using HospitalApp.Application.DTOs.Hospital;
using HospitalApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Application.Interfaces.Services
{
    public interface IHospitalService
    {
        public Task<ResultBase<Hospital>> GetHospitalsByCityIdAsync(Guid cityId);
        public Task<ResultBase<Hospital>> GetHospitalsByDistrictIdAsync(Guid districtId);
        public Task<ResultBase<Hospital>> GetHospitalByIdAsync(Guid hospitalId);
        public Task<ResultBase<HospitalListDto>> GetAllHospitalDtosAsync(Guid? districtId = null, Guid? cityId = null, Guid? departmentId = null);
        public Task<ResultBase<Hospital>> CreateHospitalAsync(CreateHospitalDto createHospitalDto);
        public Task<ResultBase> UpdateHospitalAsync(Guid id, CreateHospitalDto updateHospitalDto);
        public Task<ResultBase> DeleteHospitalAsync(Guid id);
        public Task<ResultBase<HospitalListDto>> GetHospitalWithDepartmentsAsync(Guid id);
        public Task<ResultBase> SetHospitalDepartmentsAsync(Guid hospitalId, List<Guid> departmentIds);
    }
}
