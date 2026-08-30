using HospitalApp.Application.DTOs.District;
using HospitalApp.Application.DTOs.Hospital;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HospitalApp.Presentation.Areas.Manager.ViewModels.Hospital
{
    public class HospitalIndexVM
    {
        public HospitalFormVM Hospital { get; set; } = new();
        public Guid? SelectedDistrictId { get; set; }
        public IEnumerable<DistrictListDto> Districts { get; set; } = [];
        public IEnumerable<HospitalListDto> Hospitals { get; set; } = [];
    }
}
