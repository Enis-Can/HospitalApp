using HospitalApp.Application.Common;
using HospitalApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Application.Interfaces
{
    public interface IHospitalService
    {
        public Task<ResultBase<Hospital>> GetHospitalsByCityAsync(string city);
        public Task<ResultBase<Hospital>> GetHospitalsByDistrictAsync(string district);
        public Task<ResultBase<Hospital>> GetHospitalByIDAsync(Guid hospitalID);
    }
}
