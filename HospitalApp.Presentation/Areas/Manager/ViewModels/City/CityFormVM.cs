using HospitalApp.Application.DTOs;
using System.ComponentModel.DataAnnotations;

namespace HospitalApp.Presentation.Areas.Manager.ViewModels.City
{
    public class CityFormVM
    {
        [Required(ErrorMessage = "İl adı boş bırakılamaz.")]
        [Display(Name = "İl Adı")]
        [MaxLength(50,ErrorMessage ="İl adı en fazla 50 karakter olabilir.")]
        public string Name { get; set; } = string.Empty;
    }
}
