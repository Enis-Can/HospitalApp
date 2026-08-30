using HospitalApp.Application.DTOs.Appointment;
using HospitalApp.Application.DTOs.Doctor;

namespace HospitalApp.Presentation.Areas.Doctor.ViewModels
{
    public class HistoryVM
    {
        public List<AppointmentListDto> Appointments { get; set; } = new();
        public DoctorDto Doctor { get; set; } = new();
        public bool ShowingAll { get; set; }
    }
}
