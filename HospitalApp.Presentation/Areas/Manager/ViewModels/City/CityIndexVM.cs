using HospitalApp.Application.DTOs.City;

namespace HospitalApp.Presentation.Areas.Manager.ViewModels.City
{
    public class CityIndexVM
    {
        public IEnumerable<CityListDto> Cities { get; set; } = [];
    }
}
