using System.ComponentModel.DataAnnotations;

namespace HospitalApp.Presentation.Areas.Manager.ViewModels.Manager
{
    public class ManagerFormVM : ManagerFormVMBase
    {
        [Required(ErrorMessage = "E-posta adresi boş bırakılamaz.")]
        [EmailAddress(ErrorMessage = "Lütfen geçerli bir e-posta adresi giriniz.")]
        [Display(Name = "E-posta")]
        public string Email { get; set; } = string.Empty;
        [Required(ErrorMessage = "Parola boş bırakılamaz.")]
        [DataType(DataType.Password)]
        [StringLength(20, MinimumLength = 8, ErrorMessage = "Parola 8-20 karakter arasında olmalıdır.")]
        [Display(Name = "Parola")]
        public string Password { get; set; } = string.Empty;
    }
}
