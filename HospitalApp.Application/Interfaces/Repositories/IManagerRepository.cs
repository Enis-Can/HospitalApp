using HospitalApp.Application.DTOs.Manager;
using HospitalApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Application.Interfaces.Repositories
{
    public interface IManagerRepository : IRepository<Manager>
    {
        public Task<Manager?> GetByUserIdAsync(Guid userId);
        public Task<List<ManagerListDto>> GetAllManagerDtosAsync();
        public Task<ManagerEditDto?> GetManagerEditDtoAsync(Guid id);
    }
}
