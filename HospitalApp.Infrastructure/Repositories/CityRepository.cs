using HospitalApp.Application.DTOs.City;
using HospitalApp.Application.Interfaces.Repositories;
using HospitalApp.Domain.Entities;
using HospitalApp.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Infrastructure.Repositories
{
    public class CityRepository : RepositoryBase<City>, ICityRepository
    {
        public CityRepository(SQLContext context) : base(context) { }
        public async Task<List<CityListDto>> GetAllCityDtosAsync()
            => await _context.Set<City>().Select(c => new CityListDto { Id = c.Id, Name = c.Name }).ToListAsync();
    }
}
