using HospitalApp.Application.DTOs.Department;
using HospitalApp.Application.DTOs.Hospital;
using System.ComponentModel.DataAnnotations;

namespace HospitalApp.Presentation.Areas.Manager.ViewModels.Doctor
{
    public abstract class DoctorFormVMBase
    {
        [Required(ErrorMessage = "Bölüm seçimi boş bırakılamaz.")]
        public Guid DepartmentId { get; set; }
        [Required(ErrorMessage = "Hastane seçimi boş bırakılamaz.")]
        public Guid HospitalId { get; set; }
        public IEnumerable<DepartmentListDto> Departments { get; set; } = [];
        public IEnumerable<HospitalListDto> Hospitals { get; set; } = [];
    }
}
