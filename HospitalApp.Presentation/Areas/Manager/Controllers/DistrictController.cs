using HospitalApp.Application.DTOs;
using HospitalApp.Application.DTOs.City;
using HospitalApp.Application.DTOs.District;
using HospitalApp.Application.Interfaces.Services;
using HospitalApp.Presentation.Areas.Manager.ViewModels;
using HospitalApp.Presentation.Areas.Manager.ViewModels.District;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HospitalApp.Presentation.Areas.Manager.Controllers
{
    public class DistrictController(IDistrictService districtService,ICityService cityService) : AreaControllerBase("Locations")
    {
        public async Task<IActionResult> Index(Guid? selectedCityId)
        {
            DistrictIndexVM districtIndexVM  = new()
            {
                Cities = (await cityService.GetAllCitiesAsync()).Results.Select(c => new CityListDto() { Name=c.Name, Id=c.Id }),
                Districts = (await districtService.GetAllDistrictDtosAsync(selectedCityId)).Results,
                SelectedCityId = selectedCityId
            };
            return View(districtIndexVM);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DistrictFormVM districtFormVM)
        {
            var result = await districtService.CreateDistrictAsync(new CreateDistrictDto { Name = districtFormVM.Name, CityId = districtFormVM.CityId });
            return Json(new { success = result.IsSuccess, message = result.IsSuccess ? "İlçe girdisi oluşturuldu." : result.Errors.FirstOrDefault() });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(Guid id, DistrictFormVM districtFormVM)
        {
            var result = await districtService.UpdateDistrictAsync(id, new CreateDistrictDto { Name = districtFormVM.Name, CityId = districtFormVM.CityId });
            return Json(new { success = result.IsSuccess, message = result.IsSuccess ? "İlçe girdisi güncellendi." : result.Errors.FirstOrDefault() });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await districtService.DeleteDistrictAsync(id);
            return Json(new { success = result.IsSuccess, message = result.IsSuccess ? "İlçe girdisi silindi." : result.Errors.FirstOrDefault() });
        }
    }
}
