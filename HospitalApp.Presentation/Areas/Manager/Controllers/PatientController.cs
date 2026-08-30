using HospitalApp.Application.DTOs;
using HospitalApp.Application.DTOs.Patient;
using HospitalApp.Application.Interfaces.Services;
using HospitalApp.Application.Services;
using HospitalApp.Presentation.Areas.Manager.ViewModels.Doctor;
using HospitalApp.Presentation.Areas.Manager.ViewModels.Patient;
using HospitalApp.Presentation.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace HospitalApp.Presentation.Areas.Manager.Controllers
{
    public class PatientController(IAuthService authService,IPatientService patientService ) : AreaControllerBase("Users")
    {
        public async Task<IActionResult> Index()
        {
            PatientIndexVM patientIndexVM = new()
            {
                Patients = (await patientService.GetAllPatientDtosAsync()).Results
            };
            return View(patientIndexVM);
        }
        [HttpGet]
        public IActionResult Create()
        {
            var patientFormVM = new PatientFormVM();
            return View(patientFormVM);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PatientFormVM patientFormVM)
        {
            if (!ModelState.IsValid)
            {
                return View(patientFormVM);
            }

            var createPatientDto = new RegisterPatientDto
            {
                Email = patientFormVM.Email,
                Password = patientFormVM.Password,
                FullName = patientFormVM.FullName,
                DateOfBirth = patientFormVM.DateOfBirth,
                PhoneNumber = patientFormVM.PhoneNumber
            };
            var result = await authService.RegisterPatientAsync(createPatientDto);
            if (!result.IsSuccess)
            {
                foreach (var e in result.Errors) ModelState.AddModelError(string.Empty, e);
                return View(patientFormVM);
            }
            TempData["Success"] = "Hasta girdisi başarıyla oluşturuldu.";
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {
            var patientEditDto = await patientService.GetPatientEditDtoAsync(id);
            if (patientEditDto is null) return NotFound();
            var patientEditVM = new PatientEditVM()
            {
                Email = patientEditDto.Email,
                FullName = patientEditDto.FullName,
                DateOfBirth = patientEditDto.DateOfBirth,
                PhoneNumber = patientEditDto.PhoneNumber
            };
            return View(patientEditVM);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, PatientEditVM patientEditVM)
        {
            if (!ModelState.IsValid)
            {
                return View(patientEditVM);
            }
            var result = await authService.UpdatePatientAsync(id, new RegisterPatientDto()
            {
                FullName = patientEditVM.FullName,
                PhoneNumber = patientEditVM.PhoneNumber,
                Email = patientEditVM.Email,
                DateOfBirth = patientEditVM.DateOfBirth,
                Password = patientEditVM.Password
            });
            if (!result.IsSuccess)
            {
                foreach (var error in result.Errors) ModelState.AddModelError(string.Empty, error);
                return View(patientEditVM);
            }
            TempData["Success"] = "Hasta girdisi başarıyla güncellendi.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await authService.DeletePatientAsync(id);
            return Json(new { success = result.IsSuccess, message = result.IsSuccess ? "Hasta girdisi silindi." : result.Errors.FirstOrDefault() });
        }
    }
}
