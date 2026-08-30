using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace HospitalApp.Presentation.Areas.Manager.ViewModels.Hospital
{
    public class HospitalFormVM
    {
        [Required(ErrorMessage = "Hastane adı boş bırakılamaz.")]
        [Display(Name = "Hastane Adı")]
        [MaxLength(150, ErrorMessage = "Hastane adı en fazla 150 karakter olabilir.")]
        public string Name { get; set; } = string.Empty;
        [Required(ErrorMessage = "İlçe seçimi boş bırakılamaz.")]
        [Display(Name = "İlçe")]
        public Guid DistrictId { get; set; } = Guid.Empty;
    }
}
