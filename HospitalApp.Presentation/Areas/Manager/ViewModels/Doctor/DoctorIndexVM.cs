using HospitalApp.Application.DTOs.Department;
using HospitalApp.Application.DTOs.Doctor;
using HospitalApp.Application.DTOs.Hospital;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HospitalApp.Presentation.Areas.Manager.ViewModels.Doctor
{
    public class DoctorIndexVM
    {
        public Guid? SelectedHospitalId { get; set; }
        public IEnumerable<DepartmentListDto> Departments { get; set; } = [];
        public IEnumerable<HospitalListDto> Hospitals { get; set; } = [];
        public IEnumerable<DoctorListDto> Doctors { get; set; } = [];
    }
}
