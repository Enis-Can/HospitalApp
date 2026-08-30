using HospitalApp.Application.DTOs.City;
using HospitalApp.Application.DTOs.District;

namespace HospitalApp.Presentation.Areas.Manager.ViewModels.District
{
    public class DistrictIndexVM
    {
        public DistrictFormVM District { get; set; } = new();
        public Guid? SelectedCityId { get; set; }
        public IEnumerable<CityListDto> Cities { get; set; } = [];
        public IEnumerable<DistrictListDto> Districts { get; set; } = [];
    }
}
