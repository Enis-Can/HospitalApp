using System.ComponentModel.DataAnnotations;

namespace HospitalApp.Presentation.ViewModels
{
    public class LoginVM
    {
        [EmailAddress(ErrorMessage ="Lütfen geçerli bir e-posta adresi giriniz."),Required(AllowEmptyStrings = false, ErrorMessage = "E-posta adresi boş bırakılamaz."),Display(Name = "E-posta")]
        public string Email { get; set; }
        [DataType(DataType.Password),Required(AllowEmptyStrings = false, ErrorMessage = "Parola boş bırakılamaz."),Display(Name = "Parola"),StringLength(20)]
        public string Password { get; set; }
    }
}
