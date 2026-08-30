using FluentValidation;
using HospitalApp.Application.Common;
using HospitalApp.Application.DTOs.Hospital;
using HospitalApp.Application.Interfaces.Repositories;
using HospitalApp.Application.Interfaces.Services;
using HospitalApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Application.Services
{
    public class HospitalService(IHospitalRepository hospitalRepository, IValidator<CreateHospitalDto> validator, IDepartmentRepository departmentRepository) : IHospitalService
    {
        public async Task<ResultBase<Hospital>> GetHospitalByIdAsync(Guid hospitalId)
        {
            var hospitals = await hospitalRepository.GetAllAsync(h=>h.Id==hospitalId);
            return ResultBase<Hospital>.FromResults(hospitals);
        }

        public async Task<ResultBase<Hospital>> GetHospitalsByCityIdAsync(Guid cityId)
        {
            var hospitals = await hospitalRepository.GetAllAsync(h => h.District.CityId == cityId);
            return ResultBase<Hospital>.FromResults(hospitals);
        }

        public async Task<ResultBase<Hospital>> GetHospitalsByDistrictIdAsync(Guid districtId)
        {
            var hospitals = await hospitalRepository.GetAllAsync(h => h.DistrictId == districtId);
            return ResultBase<Hospital>.FromResults(hospitals);
        }
        public async Task<ResultBase<HospitalListDto>> GetAllHospitalDtosAsync(Guid? districtId = null, Guid? cityId = null, Guid? departmentId = null)
            => ResultBase<HospitalListDto>.FromResults(await hospitalRepository.GetAllHospitalDtosAsync(districtId,cityId,departmentId));

        public async Task<ResultBase<Hospital>> CreateHospitalAsync(CreateHospitalDto createHospitalDto)
        {
            var validation = validator.Validate(createHospitalDto);
            if (!validation.IsValid) 
                return new ResultBase<Hospital> { IsSuccess = true, Errors = validation.Errors.Select(e=>e.ErrorMessage).ToList() };
            var hospital = new Hospital { Name = createHospitalDto.Name, DistrictId = createHospitalDto.DistrictId };
            await hospitalRepository.AddAsync(hospital);
            await hospitalRepository.SaveChangesAsync();
            return new ResultBase<Hospital> { IsSuccess = true, Results = new() { hospital } };
        }
        public async Task<ResultBase> UpdateHospitalAsync(Guid id, CreateHospitalDto updateHospitalDto)
        {
            var validation = validator.Validate(updateHospitalDto);
            if (!validation.IsValid)
                return new ResultBase { IsSuccess = true, Errors = validation.Errors.Select(e => e.ErrorMessage).ToList() };
            var hospital = await hospitalRepository.GetByIdAsync(id);
            if (hospital is null)
                return new ResultBase { IsSuccess = false, Errors = new() { "Güncellemek istediğiniz hastane bulunamadı." } };
            hospital.Name = updateHospitalDto.Name;
            hospital.DistrictId = updateHospitalDto.DistrictId;
            hospitalRepository.Update(hospital);
            await hospitalRepository.SaveChangesAsync();
            return new ResultBase { IsSuccess = true };
        }
        public async Task<ResultBase> DeleteHospitalAsync(Guid id)
        {
            var hospital = await hospitalRepository.GetByIdAsync(id);
            if (hospital is null)
                return new ResultBase { IsSuccess = false, Errors = new() { "Silmek istediğiniz hastane bulunamadı." } };
            hospitalRepository.Delete(hospital);
            if (!(await hospitalRepository.SaveChangesAsync()))
                return new ResultBase { IsSuccess = false, Errors = new() { "Bu hastaneye bağlı bir doktor bulunduğu için silme işlemi gerçekleştirilemedi." } };
            return new ResultBase { IsSuccess = true };
        }
        public async Task<ResultBase<HospitalListDto>> GetHospitalWithDepartmentsAsync(Guid id)
            => new ResultBase<HospitalListDto>() { IsSuccess = true, Results = new() { (await hospitalRepository.GetDtoWithDepartmentsAsync(id)) } };

        public async Task<ResultBase> SetHospitalDepartmentsAsync(Guid hospitalId, List<Guid> departmentIds)
        {
            var hospital = await hospitalRepository.GetWithDepartmentsAsync(hospitalId);
            if (hospital is null) return new ResultBase<HospitalListDto> { IsSuccess = false, Errors = new() { "Hastane bulunamadı." } };

            hospital.Departments.Clear();
            var departments = await departmentRepository.GetAllAsync(d => departmentIds.Contains(d.Id));
            foreach (var d in departments) hospital.Departments.Add(d);

            await hospitalRepository.SaveChangesAsync();
            return new ResultBase { IsSuccess = true };
        }

    }
}
