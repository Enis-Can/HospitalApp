using HospitalApp.Domain.Enums;

namespace HospitalApp.Domain.Entities
{
    public class Appointment : TableEntity
    {
        public Guid PatientId { get; set; }
        public Patient Patient { get; set; }
        public Guid DoctorId { get; set; }
        public Doctor Doctor { get; set; }
        public Guid HospitalId { get; set; }
        public Hospital Hospital { get; set; }
        public DateTime Date { get; set; }
        public Guid DepartmentId { get; set; }
        public Department Department { get; set; }
        public int Duration { get; set; } = 30;
        public AppointmentStatus Status { get; set; } = AppointmentStatus.Pending;
        public string? Notes { get; set; }
    }
}