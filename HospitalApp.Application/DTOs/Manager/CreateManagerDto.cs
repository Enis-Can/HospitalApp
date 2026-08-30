namespace HospitalApp.Application.DTOs.Manager
{
    public class CreateManagerDto : CreateDtoBase 
    { 
        public string? Email { get; set; } 
        public string? Password { get; set; } 
        public Guid HospitalId { get; set; } 
    }
}
