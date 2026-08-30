using System.ComponentModel.DataAnnotations;

namespace HospitalApp.Presentation.Areas.Manager.ViewModels.Doctor
{
    public class DoctorFormVM : DoctorFormVMBase
    {
        [Required(ErrorMessage = "E-posta boş bırakılamaz.")]
        [EmailAddress(ErrorMessage = "Lütfen geçerli bir e-posta adresi giriniz.")]
        [Display(Name ="E-posta")]
        public string Email { get; set; }
        [Required(ErrorMessage = "Parola boş bırakılamaz.")]
        [DataType(DataType.Password)]
        [StringLength(20, MinimumLength = 8)]
        [Display(Name = "Parola")]
        public string Password { get; set; }
        [Required(ErrorMessage = "İsim alanı boş bırakılamaz.")]
        [StringLength(100)]
        [Display(Name = "Ad Soyad")]
        public string FullName { get; set; }
    }
}
