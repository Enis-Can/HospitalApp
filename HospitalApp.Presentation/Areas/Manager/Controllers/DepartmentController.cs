using HospitalApp.Application.DTOs;
using HospitalApp.Application.DTOs.Department;
using HospitalApp.Application.Interfaces.Services;
using HospitalApp.Application.Services;
using HospitalApp.Presentation.Areas.Manager.ViewModels.Department;
using Microsoft.AspNetCore.Mvc;

namespace HospitalApp.Presentation.Areas.Manager.Controllers
{
    public class DepartmentController(IDepartmentService departmentService) : AreaControllerBase("Departments")
    {
        public async Task<IActionResult> Index()
        {
            DepartmentIndexVM departmentIndexVM = new DepartmentIndexVM() { Departments = (await departmentService.GetAllDepartmentDtosAsync()).Results};
            return View(departmentIndexVM);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DepartmentFormVM departmentFormVM)
        {
            var result = await departmentService.CreateDepartmentAsync(new CreateDepartmentDto { Name = departmentFormVM.Name });
            return Json(new { success = result.IsSuccess, message = result.IsSuccess ? "Bölüm girdisi oluşturuldu." : result.Errors.FirstOrDefault() });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(Guid id, DepartmentFormVM departmentFormVM)
        {
            var result = await departmentService.UpdateDepartmentAsync(id, new CreateDepartmentDto { Name = departmentFormVM.Name });
            return Json(new { success = result.IsSuccess, message = result.IsSuccess ? "Bölüm girdisi güncellendi." : result.Errors.FirstOrDefault() });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await departmentService.DeleteDepartmentAsync(id);
            return Json(new { success = result.IsSuccess, message = result.IsSuccess ? "Bölüm girdisi silindi." : result.Errors.FirstOrDefault() });
        }
    }
}
