using HospitalApp.Application.DTOs.Hospital;
using System.ComponentModel.DataAnnotations;

namespace HospitalApp.Presentation.Areas.Manager.ViewModels.Manager
{
    public class ManagerFormVMBase
    {
        [Required(ErrorMessage = "Ad soyad boş bırakılamaz.")]
        [Display(Name = "Ad Soyad")]
        [MaxLength(100,ErrorMessage ="Ad Soyad en fazla 100 karakter olabilir.")]
        public string FullName { get; set; } = string.Empty;
        [Required(ErrorMessage = "Hastane seçimi boş bırakılamaz.")]
        public Guid HospitalId { get; set; }
        public IEnumerable<HospitalListDto> Hospitals { get; set; } = [];
    }
}
