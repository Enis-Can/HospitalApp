using System.ComponentModel.DataAnnotations;

namespace HospitalApp.Presentation.Areas.Manager.ViewModels.Patient
{
    public class PatientFormVMBase
    {
        [Required(ErrorMessage = "Ad soyad boş bırakılamaz.")]
        [Display(Name = "Ad Soyad")]
        [MaxLength(100, ErrorMessage = "Ad Soyad en fazla 100 karakter olabilir.")]
        public string FullName { get; set; } = string.Empty;
        [Required(ErrorMessage = "Doğum tarihi boş bırakılamaz.")]
        [DataType(DataType.Date)]
        [Display(Name = "Doğum tarihi")]
        public DateTime DateOfBirth { get; set; }
        [Required(ErrorMessage = "Telefon numarası boş bırakılamaz.")]
        [Phone(ErrorMessage = "Lütfen geçerli bir telefon numarası giriniz.")]
        [Display(Name = "Telefon Numarası")]
        public string PhoneNumber { get; set; } = string.Empty;
    }
}
