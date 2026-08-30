using System.ComponentModel.DataAnnotations;

namespace HospitalApp.Presentation.ViewModels
{
    public class RegisterVM
    {
        [Required(ErrorMessage = "E-posta adresi boş bırakılamaz.")]
        [EmailAddress(ErrorMessage = "Lütfen geçerli bir e-posta adresi giriniz.")]
        [Display(Name = "E-posta")]
        public string Email { get; set; }
        [Required(ErrorMessage = "Parola boş bırakılamaz.")]
        [DataType(DataType.Password)]
        [StringLength(20, MinimumLength = 8, ErrorMessage = "Parola 8-20 karakter arasında olmalıdır.")]
        [Display(Name = "Parola")]
        public string Password { get; set; }
        [Required(ErrorMessage = "Parola tekrarı boş bırakılamaz.")]
        [DataType(DataType.Password)]
        [Compare(nameof(Password), ErrorMessage = "Parolalar eşleşmiyor.")]
        [Display(Name = "Parola (Tekrar)")]
        public string ConfirmPassword { get; set; }
        [Required(ErrorMessage = "Ad soyad boş bırakılamaz.")]
        [Display(Name ="Ad Soyad")]
        public string FullName { get; set; }
        [Required(ErrorMessage ="Telefon numarası boş bırakılamaz.")]
        [Phone(ErrorMessage ="Lütfen geçerli bir telefon numarası giriniz.")]
        [Display(Name ="Telefon Numarası")]
        public string PhoneNumber { get; set; }
        [Required(ErrorMessage ="Doğum tarihi boş bırakılamaz.")]
        [DataType(DataType.Date)]
        [Display(Name ="Doğum tarihi")]
        public DateTime DateOfBirth { get; set; }
    }
}
