using FluentValidation;
using HospitalApp.Application.Common;
using HospitalApp.Application.DTOs.Department;
using HospitalApp.Application.Interfaces.Repositories;
using HospitalApp.Application.Interfaces.Services;
using HospitalApp.Application.Validators;
using HospitalApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Application.Services
{
    public class DepartmentService(IDepartmentRepository departmentRepository,IValidator<CreateDepartmentDto> validator) : IDepartmentService
    {
        public async Task<ResultBase<DepartmentListDto>> GetAllDepartmentDtosAsync()
            => ResultBase<DepartmentListDto>.FromResults(await departmentRepository.GetAllDepartmentDtosAsync());

        public async Task<ResultBase<Department>> GetAllDepartmentsAsync()
            => ResultBase<Department>.FromResults(await departmentRepository.GetAllAsync());
        public async Task<ResultBase> CreateDepartmentAsync(CreateDepartmentDto createDepartmentDto)
        {
            var validation = await validator.ValidateAsync(createDepartmentDto);
            if (!validation.IsValid)
                return new ResultBase { IsSuccess = false, Errors=validation.Errors.Select(e=>e.ErrorMessage).ToList()};
            var department = new Department { Name = createDepartmentDto.Name };
            await departmentRepository.AddAsync(department);
            await departmentRepository.SaveChangesAsync();
            return new ResultBase { IsSuccess = true };
        }
        public async Task<ResultBase> UpdateDepartmentAsync(Guid id, CreateDepartmentDto updateDepartmentDto)
        {
            var validation = await validator.ValidateAsync(updateDepartmentDto);
            if(!validation.IsValid)
                return new ResultBase { IsSuccess = false, Errors = validation.Errors.Select(e => e.ErrorMessage).ToList() };
            var department = await departmentRepository.GetByIdAsync(id);
            if(department is null)
                return new ResultBase { IsSuccess = false, Errors = new() { "Bölüm bulunamadı." } };
            department.Name = updateDepartmentDto.Name;
            departmentRepository.Update(department);
            await departmentRepository.SaveChangesAsync();
            return new ResultBase { IsSuccess = true };
        }
        public async Task<ResultBase> DeleteDepartmentAsync(Guid id)
        {
            var department = await departmentRepository.GetByIdAsync(id);
            if (department is null)
                return new ResultBase { IsSuccess = false, Errors = new() { "Bölüm bulunamadı." } };
            departmentRepository.Delete(department);
            await departmentRepository.SaveChangesAsync();
            return new ResultBase { IsSuccess = true };
        }
    }
}
