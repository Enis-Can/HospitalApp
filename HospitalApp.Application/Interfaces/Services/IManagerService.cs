using HospitalApp.Application.Common;
using HospitalApp.Application.DTOs.Manager;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Application.Interfaces.Services
{
    public interface IManagerService
    {
        public Task<ResultBase<ManagerListDto>> GetAllManagersAsync();
        public Task<ManagerEditDto?> GetManagerEditDtoAsync(Guid id);
    }
}
