using HospitalApp.Application.Common;
using HospitalApp.Application.DTOs.City;
using HospitalApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Application.Interfaces.Services
{
    public interface ICityService
    {
        public Task<ResultBase<CityListDto>> GetAllCitiesAsync();
        public Task<ResultBase<City>> CreateCityAsync(CreateCityDto createCityDto);
        public Task<ResultBase> UpdateCityAsync(Guid id, CreateCityDto updateCityDto);
        public Task<ResultBase> DeleteCityAsync(Guid id);
    }
}
