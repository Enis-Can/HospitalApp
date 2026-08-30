using HospitalApp.Application.DTOs.District;
using HospitalApp.Application.Interfaces.Repositories;
using HospitalApp.Domain.Entities;
using HospitalApp.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace HospitalApp.Infrastructure.Repositories
{
    public class DistrictRepository : RepositoryBase<District>, IDistrictRepository
    {
        public DistrictRepository(SQLContext context) : base(context) { }
        public async Task<List<DistrictListDto>> GetAllDistrictDtosAsync(Guid? cityId)
        {
            var query = _context.Set<District>().AsQueryable();
            if (cityId.HasValue) query = query.Where(d => d.CityId == cityId.Value);
            return await query.Select(d => new DistrictListDto 
            { 
                Id = d.Id, 
                Name = d.Name, 
                CityName = d.City.Name 
            }).ToListAsync();
        }
    }
}
