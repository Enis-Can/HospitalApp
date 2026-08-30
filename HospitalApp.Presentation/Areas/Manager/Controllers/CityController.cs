using HospitalApp.Application.DTOs;
using HospitalApp.Application.DTOs.City;
using HospitalApp.Application.Interfaces.Services;
using HospitalApp.Application.Services;
using HospitalApp.Presentation.Areas.Manager.ViewModels.City;
using Microsoft.AspNetCore.Mvc;

namespace HospitalApp.Presentation.Areas.Manager.Controllers
{
    public class CityController(ICityService cityService) : AreaControllerBase("Locations")
    {
        public async Task<IActionResult> Index()
        {
            CityIndexVM cityIndexVM = new CityIndexVM() { Cities = (await cityService.GetAllCitiesAsync()).Results };
            return View(cityIndexVM);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CityFormVM cityFormVM)
        {
            var result = await cityService.CreateCityAsync(new CreateCityDto { Name = cityFormVM.Name });
            return Json(new { success = result.IsSuccess, message = result.IsSuccess ? "İl girdisi oluşturuldu." : result.Errors.FirstOrDefault() });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(Guid id, CityFormVM cityFormVM)
        {
            var result = await cityService.UpdateCityAsync(id, new CreateCityDto { Name = cityFormVM.Name });
            return Json(new { success = result.IsSuccess, message = result.IsSuccess ? "İl girdisi güncellendi." : result.Errors.FirstOrDefault() });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await cityService.DeleteCityAsync(id);
            return Json(new { success = result.IsSuccess, message = result.IsSuccess ? "İl girdisi silindi." : result.Errors.FirstOrDefault() });
        }
    }
}
