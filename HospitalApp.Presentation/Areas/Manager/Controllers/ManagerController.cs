using HospitalApp.Application.DTOs;
using HospitalApp.Application.DTOs.Doctor;
using HospitalApp.Application.DTOs.Manager;
using HospitalApp.Application.Interfaces.Services;
using HospitalApp.Application.Services;
using HospitalApp.Infrastructure.Identity;
using HospitalApp.Presentation.Areas.Manager.ViewModels.Doctor;
using HospitalApp.Presentation.Areas.Manager.ViewModels.Manager;
using Microsoft.AspNetCore.Mvc;

namespace HospitalApp.Presentation.Areas.Manager.Controllers
{
    public class ManagerController(IAuthService authService, IManagerService managerService, IHospitalService hospitalService) : AreaControllerBase("Users")
    {
        public async Task<IActionResult> Index()
        {
            ManagerIndexVM managerIndexVM = new()
            {
                Managers = (await managerService.GetAllManagersAsync()).Results
            };
            return View(managerIndexVM);
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var managerFormVM = new ManagerFormVM();
            await PopulateDropdownsAsync(managerFormVM);
            return View(managerFormVM);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ManagerFormVM managerFormVM)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdownsAsync(managerFormVM);
                return View(managerFormVM);
            }

            var createManagerDto = new CreateManagerDto
            {
                Email = managerFormVM.Email,
                Password = managerFormVM.Password,
                Name = managerFormVM.FullName,
                HospitalId = managerFormVM.HospitalId
            };
            var result = await authService.CreateManagerAsync(createManagerDto);
            if (!result.IsSuccess)
            {
                foreach (var e in result.Errors) ModelState.AddModelError(string.Empty, e);
                await PopulateDropdownsAsync(managerFormVM);
                return View(managerFormVM);
            }
            TempData["Success"] = "Yönetici girdisi başarıyla oluşturuldu.";
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {
            var managerEditDto = await managerService.GetManagerEditDtoAsync(id);
            if (managerEditDto is null) return NotFound();
            var managerEditVm = new ManagerEditVM()
            {
                Email = managerEditDto.Email,
                FullName = managerEditDto.FullName,
                HospitalId = managerEditDto.HospitalId
            };
            await PopulateDropdownsAsync(managerEditVm);
            return View(managerEditVm);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, ManagerEditVM managerEditVm)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdownsAsync(managerEditVm);
                return View(managerEditVm);
            }
            var result = await authService.UpdateDoctorAsync(id, new CreateDoctorDto()
            {
                Name = managerEditVm.FullName,
                Email = managerEditVm.Email,
                HospitalId = managerEditVm.HospitalId
            });
            if (!result.IsSuccess)
            {
                foreach (var error in result.Errors) ModelState.AddModelError(string.Empty, error);
                await PopulateDropdownsAsync(managerEditVm);
                return View(managerEditVm);
            }
            TempData["Success"] = "Yönetici girdisi başarıyla güncellendi.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await authService.DeleteManagerAsync(id);
            return Json(new { success = result.IsSuccess, message = result.IsSuccess ? "Yönetici girdisi silindi." : result.Errors.FirstOrDefault() });
        }
        private async Task PopulateDropdownsAsync(ManagerFormVMBase managerFormVMBase)
        {
            managerFormVMBase.Hospitals = (await hospitalService.GetAllHospitalDtosAsync()).Results;
        }
    }
}
