using FluentValidation;
using HospitalApp.Application.Common;
using HospitalApp.Application.DTOs.District;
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
    public class DistrictService(IDistrictRepository districtRepository, IValidator<CreateDistrictDto> validator) : IDistrictService
    {
        public async Task<ResultBase<District>> GetDistrictsByCityIdAsync(Guid cityId)
            => ResultBase<District>.FromResults(await districtRepository.GetAllAsync(d => d.CityId == cityId));
        public async Task<ResultBase<DistrictListDto>> GetAllDistrictDtosAsync(Guid? cityId = null)
            => ResultBase<DistrictListDto>.FromResults(await districtRepository.GetAllDistrictDtosAsync(cityId));

        public async Task<ResultBase<District>> CreateDistrictAsync(CreateDistrictDto createDistrictDto)
        {
            var validation = validator.Validate(createDistrictDto);
            if (!validation.IsValid)
                return new ResultBase<District> { IsSuccess = true, Errors = validation.Errors.Select(e=>e.ErrorMessage).ToList() };
            var district = new District { Name = createDistrictDto.Name, CityId = createDistrictDto.CityId };
            await districtRepository.AddAsync(district);
            await districtRepository.SaveChangesAsync();
            return new ResultBase<District> { IsSuccess = true, Results = new() { district } };
        }
        public async Task<ResultBase> UpdateDistrictAsync(Guid id, CreateDistrictDto updateDistrictDto)
        {
            var validation = validator.Validate(updateDistrictDto);
            if (!validation.IsValid)
                return new ResultBase { IsSuccess = false, Errors = validation.Errors.Select(e => e.ErrorMessage).ToList() };
            var district = await districtRepository.GetByIdAsync(id);
            if (district is null)
                return new ResultBase { IsSuccess = false, Errors = new() { "Güncellemek istediğiniz ilçe bulunamadı." } };
            district.Name = updateDistrictDto.Name;
            district.CityId = updateDistrictDto.CityId;
            districtRepository.Update(district);
            await districtRepository.SaveChangesAsync();
            return new ResultBase { IsSuccess = true };
        }
        public async Task<ResultBase> DeleteDistrictAsync(Guid id)
        {
            var city = await districtRepository.GetByIdAsync(id);
            if (city is null)
                return new ResultBase { IsSuccess = false, Errors = new() { "Silmek istediğiniz ilçe bulunamadı." } };
            districtRepository.Delete(city);
            if (!(await districtRepository.SaveChangesAsync()))
                return new ResultBase { IsSuccess = false, Errors = new() { "Bu ilçeyee bağlı bir hastane bulunduğu için silme işlemi gerçekleştirilemedi." } };
            return new ResultBase { IsSuccess = true };
        }
    }
}
