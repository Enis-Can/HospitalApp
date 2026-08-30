using HospitalApp.Application.DTOs.Appointment;
using HospitalApp.Application.DTOs.Patient;

namespace HospitalApp.Presentation.Areas.Patient.ViewModels
{
    public class HomeVM
    {
        public List<AppointmentListDto> Appointments { get; set; } = new();
        public PatientDto Patient { get; set; } = new();
    }
}
