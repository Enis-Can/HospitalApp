using HospitalApp.Application.DTOs;
using System.ComponentModel.DataAnnotations;

namespace HospitalApp.Presentation.Areas.Manager.ViewModels.Doctor
{
    public class DoctorEditVM : DoctorFormVMBase
    {
        [StringLength(100, ErrorMessage ="Ad soyad 100 karakterden az olmalıdır.")]
        [Display(Name = "Ad Soyad")]
        public string? FullName { get; set; }
        [EmailAddress(ErrorMessage ="Geçerli bir e-posta adresi giriniz.")]
        [Display(Name = "E-posta")]
        public string? Email { get; set; }
        [DataType(DataType.Password, ErrorMessage = "Geçerli bir şifre giriniz.")]
        [StringLength(20, MinimumLength = 8, ErrorMessage = "Parola 8-20 karakter arasında olmalıdır.")]
        [Display(Name = "Yeni Parola")]
        public string? NewPassword { get; set; }
    }
}
