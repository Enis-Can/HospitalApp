using HospitalApp.Application.Common;
using HospitalApp.Application.DTOs.Manager;
using HospitalApp.Application.Interfaces.Repositories;
using HospitalApp.Application.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Application.Services
{
    public class ManagerService(IManagerRepository managerRepository) : IManagerService
    {
        public async Task<ResultBase<ManagerListDto>> GetAllManagersAsync()
            => ResultBase<ManagerListDto>.FromResults(await managerRepository.GetAllManagerDtosAsync());
        public async Task<ManagerEditDto?> GetManagerEditDtoAsync(Guid id) 
            => await managerRepository.GetManagerEditDtoAsync(id);
    }
}
