using HospitalApp.Application.Common;
using HospitalApp.Application.Interfaces;
using HospitalApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Application.Services
{
    public class HospitalService(IHospitalRepository hospitalRepository) : IHospitalService
    {
        protected IHospitalRepository HospitalRepository = hospitalRepository;
        public async Task<ResultBase<Hospital>> GetHospitalByIDAsync(Guid hospitalID)
        {
            var hospitals = await HospitalRepository.GetAllAsync(h=>h.Id==hospitalID);
            return ResultBase<Hospital>.FromResults(hospitals, "Hastane bulunamadı.");
        }

        public async Task<ResultBase<Hospital>> GetHospitalsByCityAsync(string city)
        {
            var hospitals = await HospitalRepository.GetAllAsync(h => h.City == city);
            return ResultBase<Hospital>.FromResults(hospitals, "Bu ile ait bir hastane bulunamadı.");
        }

        public async Task<ResultBase<Hospital>> GetHospitalsByDistrictAsync(string district)
        {
            var hospitals = await HospitalRepository.GetAllAsync(h => h.District == district);
            return ResultBase<Hospital>.FromResults(hospitals, "Bu ilçeye ait bir hastane bulunamadı.");
        }
    }
}
