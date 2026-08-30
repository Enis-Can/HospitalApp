using HospitalApp.Application.DTOs;
using HospitalApp.Application.DTOs.Department;
using HospitalApp.Application.DTOs.Doctor;
using HospitalApp.Application.DTOs.Hospital;
using HospitalApp.Application.Interfaces.Services;
using HospitalApp.Presentation.Areas.Manager.ViewModels.Doctor;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HospitalApp.Presentation.Areas.Manager.Controllers
{
    public class DoctorController(IDoctorService doctorService, 
        IAuthService authService,
        IDepartmentService departmentService,
        IHospitalService hospitalService) : AreaControllerBase("Users")
    {
        public async Task<IActionResult> Index(Guid? selectedHospitalId)
        {
            DoctorIndexVM doctorIndexVM = new()
            {
                Departments = (await departmentService.GetAllDepartmentsAsync()).Results.Select(d => new DepartmentListDto { Name = d.Name, Id = d.Id }),
                Hospitals = (await hospitalService.GetAllHospitalDtosAsync()).Results.Select(h => new HospitalListDto { Name= h.Name, Id = h.Id }),
                Doctors = (await doctorService.GetAllDoctorDtosAsync(selectedHospitalId)).Results,
                SelectedHospitalId = selectedHospitalId
            };
            return View(doctorIndexVM);
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var doctorFormVM = new DoctorFormVM();
            await PopulateDropdownsAsync(doctorFormVM);
            return View(doctorFormVM);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DoctorFormVM doctorFormVM)
        {
            if (!ModelState.IsValid) 
            { 
                await PopulateDropdownsAsync(doctorFormVM); 
                return View(doctorFormVM); 
            }

            var createDoctorDto = new CreateDoctorDto 
            { 
                Email = doctorFormVM.Email, 
                Password = doctorFormVM.Password, 
                Name = doctorFormVM.FullName, 
                DepartmentId = doctorFormVM.DepartmentId, 
                HospitalId = doctorFormVM.HospitalId 
            };
            var result = await authService.CreateDoctorAsync(createDoctorDto);
            if (!result.IsSuccess)
            {
                foreach (var e in result.Errors) ModelState.AddModelError(string.Empty, e);
                await PopulateDropdownsAsync(doctorFormVM);
                return View(doctorFormVM);
            }
            TempData["Success"] = "Doktor girdisi başarıyla oluşturuldu.";
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {
            var doctorEditDto = await doctorService.GetDoctorEditDtoAsync(id);
            if (doctorEditDto is null) return NotFound();
            var doctorEditVm = new DoctorEditVM() 
            { 
                Email = doctorEditDto.Email, 
                FullName = doctorEditDto.FullName, 
                DepartmentId = doctorEditDto.DepartmentId, 
                HospitalId = doctorEditDto.HospitalId 
            };
            await PopulateDropdownsAsync(doctorEditVm);
            return View(doctorEditVm);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, DoctorEditVM doctorEditVM)
        {
            if(!ModelState.IsValid) 
            {
                await PopulateDropdownsAsync(doctorEditVM);
                return View(doctorEditVM);
            }
            var result = await authService.UpdateDoctorAsync(id, new CreateDoctorDto() 
            { 
                Name = doctorEditVM.FullName, 
                DepartmentId = doctorEditVM.DepartmentId, 
                Email = doctorEditVM.Email, 
                HospitalId = doctorEditVM.HospitalId, 
                Password = doctorEditVM.NewPassword 
            });
            if (!result.IsSuccess)
            {
                foreach (var error in result.Errors) ModelState.AddModelError(string.Empty,error);
                await PopulateDropdownsAsync(doctorEditVM);
                return View(doctorEditVM);
            }
            TempData["Success"] = "Doktor girdisi başarıyla güncellendi.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await authService.DeleteDoctorAsync(id);
            return Json(new { success = result.IsSuccess, message = result.IsSuccess ? "Doktor girdisi silindi." : result.Errors.FirstOrDefault() });
        }

        private async Task PopulateDropdownsAsync(DoctorFormVMBase doctorFromVMBase)
        {
            doctorFromVMBase.Departments = (await departmentService.GetAllDepartmentDtosAsync()).Results;
            doctorFromVMBase.Hospitals = (await hospitalService.GetAllHospitalDtosAsync()).Results;
        }
    }
}
