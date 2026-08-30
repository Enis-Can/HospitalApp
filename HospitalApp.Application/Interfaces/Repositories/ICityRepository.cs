using HospitalApp.Application.DTOs.City;
using HospitalApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Application.Interfaces.Repositories
{
    public interface ICityRepository : IRepository<City>
    {
        public Task<List<CityListDto>> GetAllCityDtosAsync();
    }
}
