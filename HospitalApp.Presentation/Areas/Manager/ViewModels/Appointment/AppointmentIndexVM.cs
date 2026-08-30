using HospitalApp.Application.DTOs.Appointment;

namespace HospitalApp.Presentation.Areas.Manager.ViewModels.Appointment
{
    public class AppointmentIndexVM
    {
        public IEnumerable<AppointmentListDto> Appointments { get; set; } = [];
    }
}
