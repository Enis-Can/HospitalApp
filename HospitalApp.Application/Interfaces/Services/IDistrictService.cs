using HospitalApp.Application.Common;
using HospitalApp.Application.DTOs.District;
using HospitalApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Application.Interfaces.Services
{
    public interface IDistrictService
    {
        public Task<ResultBase<District>> GetDistrictsByCityIdAsync(Guid cityId);
        public Task<ResultBase<DistrictListDto>> GetAllDistrictDtosAsync(Guid? cityId = null);
        public Task<ResultBase<District>> CreateDistrictAsync(CreateDistrictDto createDistrictDto);
        public Task<ResultBase> UpdateDistrictAsync(Guid id, CreateDistrictDto updateDistrictDto);
        public Task<ResultBase> DeleteDistrictAsync(Guid id);
    }
}
