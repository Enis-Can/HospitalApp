using HospitalApp.Application.DTOs.District;
using HospitalApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Application.Interfaces.Repositories
{
    public interface IDistrictRepository : IRepository<District>
    {
        public Task<List<DistrictListDto>> GetAllDistrictDtosAsync(Guid? cityId = null);
    }
}
