using HospitalApp.Application.DTOs.Appointment;
using HospitalApp.Application.DTOs.Doctor;

namespace HospitalApp.Presentation.Areas.Doctor.ViewModels
{
    public class HomeVM
    {
        public DoctorDto Doctor { get; set; }
        public List<AppointmentListDto> Appointments { get; set; } = new();
    }
}
