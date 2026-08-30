using HospitalApp.Application.DTOs;
using System.ComponentModel.DataAnnotations;

namespace HospitalApp.Presentation.Areas.Manager.ViewModels.District
{
    public class DistrictFormVM
    {
        [Required(ErrorMessage = "İlçe adı boş bırakılamaz.")]
        [Display(Name = "İlçe Adı")]
        [MaxLength(100, ErrorMessage = "İlçe adı en fazla 100 karakter olabilir.")]
        public string Name { get; set; } = string.Empty;
        [Required(ErrorMessage = "İl seçimi boş bırakılamaz.")]
        [Display(Name = "İl")]
        public Guid CityId { get; set; } = Guid.Empty;
    }
}
