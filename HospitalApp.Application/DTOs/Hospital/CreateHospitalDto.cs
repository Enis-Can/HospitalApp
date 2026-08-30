namespace HospitalApp.Application.DTOs.Hospital
{
    public class CreateHospitalDto : CreateDtoBase 
    { 
        public Guid DistrictId { get; set; } 
    }
}
