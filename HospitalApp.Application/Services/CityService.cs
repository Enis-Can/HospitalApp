using FluentValidation;
using HospitalApp.Application.Common;
using HospitalApp.Application.DTOs.City;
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
    public class CityService(ICityRepository cityRepository,IValidator<CreateCityDto> validator) : ICityService
    {
        public async Task<ResultBase<CityListDto>> GetAllCitiesAsync()
            => ResultBase<CityListDto>.FromResults(await cityRepository.GetAllCityDtosAsync());
        public async Task<ResultBase<City>> CreateCityAsync(CreateCityDto createCityDto)
        {
            var validation = validator.Validate(createCityDto);
            if (!validation.IsValid)
                return new ResultBase<City> { IsSuccess = false, Errors = validation.Errors.Select(e=>e.ErrorMessage).ToList() };
            var city = new City { Name = createCityDto.Name };
            await cityRepository.AddAsync(city);
            await cityRepository.SaveChangesAsync();
            return new ResultBase<City> { IsSuccess = true, Results = new() { city } };
        }
        public async Task<ResultBase> UpdateCityAsync(Guid id, CreateCityDto updateCityDto)
        {
            var validation = validator.Validate(updateCityDto);
            if (!validation.IsValid)
                return new ResultBase { IsSuccess = false, Errors = validation.Errors.Select(e => e.ErrorMessage).ToList() };
            var city = await cityRepository.GetByIdAsync(id);
            if (city is null)
                return new ResultBase { IsSuccess = false, Errors = new() { "Güncellemek istediğiniz il bulunamadı." } };
            city.Name = updateCityDto.Name;
            cityRepository.Update(city);
            await cityRepository.SaveChangesAsync();
            return new ResultBase { IsSuccess = true };
        }
        public async Task<ResultBase> DeleteCityAsync(Guid id) {
            var city = await cityRepository.GetByIdAsync(id);
            if (city is null)
                return new ResultBase { IsSuccess = false, Errors = new() { "Silmek istediğiniz il bulunamadı." } };
            cityRepository.Delete(city);
            if(!(await cityRepository.SaveChangesAsync()))
                return new ResultBase { IsSuccess = false, Errors = new() { "Bu ile bağlı bir ilçe bulunduğu için silme işlemi gerçekleştirilemedi." } };
            return new ResultBase { IsSuccess = true };
        }
    }
}
