namespace HospitalApp.Application.DTOs.District
{
    public class CreateDistrictDto : CreateDtoBase 
    { 
        public Guid CityId { get; set; } 
    }
}
