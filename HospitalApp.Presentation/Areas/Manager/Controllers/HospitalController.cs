using HospitalApp.Application.DTOs;
using HospitalApp.Application.DTOs.District;
using HospitalApp.Application.DTOs.Hospital;
using HospitalApp.Application.Interfaces.Services;
using HospitalApp.Application.Services;
using HospitalApp.Presentation.Areas.Manager.ViewModels.Hospital;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HospitalApp.Presentation.Areas.Manager.Controllers
{
    public class HospitalController(IHospitalService hospitalService, IDistrictService districtService, IDepartmentService departmentService) : AreaControllerBase("Hospitals")
    {
        public async Task<IActionResult> Index(Guid? selectedDistrictId)
        {
            HospitalIndexVM hospitalIndexVM = new()
            {
                Hospital = new(),
                Districts = (await districtService.GetAllDistrictDtosAsync()).Results.Select(d => new DistrictListDto() { CityName = d.CityName, Name = d.Name, Id=d.Id}),
                Hospitals = (await hospitalService.GetAllHospitalDtosAsync(selectedDistrictId)).Results,
                SelectedDistrictId = selectedDistrictId
            };
            return View(hospitalIndexVM);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(HospitalFormVM hospitalFormVM)
        {
            var result = await hospitalService.CreateHospitalAsync(new CreateHospitalDto { Name = hospitalFormVM.Name, DistrictId = hospitalFormVM.DistrictId });
            return Json(new { success = result.IsSuccess, message = result.IsSuccess ? "Hastane girdisi oluşturuldu." : result.Errors.FirstOrDefault() });
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(Guid id, HospitalFormVM hospitalFormVM)
        {
            var result = await hospitalService.UpdateHospitalAsync(id, new CreateHospitalDto { Name = hospitalFormVM.Name, DistrictId = hospitalFormVM.DistrictId });
            return Json(new { success = result.IsSuccess, message = result.IsSuccess ? "Hastane girdisi güncellendi." : result.Errors.FirstOrDefault() });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await hospitalService.DeleteHospitalAsync(id);
            return Json(new { success = result.IsSuccess, message = result.IsSuccess ? "Hastane girdisi silindi." : result.Errors.FirstOrDefault() });
        }
        [HttpGet]
        public async Task<IActionResult> Departments(Guid id)
        {
            var hospital = (await hospitalService.GetHospitalWithDepartmentsAsync(id)).Results.FirstOrDefault();
            if (hospital is null) return NotFound();
            return View(new HospitalDepartmentsVM
            {
                HospitalId = hospital.Id,
                HospitalName = hospital.Name,
                SelectedDepartmentIds = hospital.Departments.Select(d => d.Id).ToList(),
                AllDepartments = (await departmentService.GetAllDepartmentDtosAsync()).Results
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Departments(Guid id, List<Guid> selectedDepartmentIds)
        {
            var result = await hospitalService.SetHospitalDepartmentsAsync(id, selectedDepartmentIds ?? new());
            TempData[result.IsSuccess ? "Success" : "Error"] = result.IsSuccess ? "Bölümler güncellendi." : result.Errors.FirstOrDefault();
            return RedirectToAction("Index");
        }
    }
}
