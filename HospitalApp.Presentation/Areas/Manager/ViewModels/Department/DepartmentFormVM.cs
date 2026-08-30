using HospitalApp.Application.DTOs;
using System.ComponentModel.DataAnnotations;

namespace HospitalApp.Presentation.Areas.Manager.ViewModels.Department
{
    public class DepartmentFormVM
    {
        [Required(ErrorMessage ="Bölüm adı boş bırakılamaz.")]
        [Display(Name ="Bölüm Adı")]
        [MaxLength(100,ErrorMessage ="Bölüm adı en fazla 100 karakter olabilir.")]
        public string Name { get; set; } = string.Empty;
    }
}
