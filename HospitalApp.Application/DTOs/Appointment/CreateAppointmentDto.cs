using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Application.DTOs.Appointment
{
    public class CreateAppointmentDto
    {
        public DateTime Date { get; set; }
        public int Duration { get; set; }
        public Guid PatientId { get; set; }
        public Guid DoctorId { get; set; }
        public Guid DepartmentId { get; set; }
        public Guid HospitalId { get; set; }
        public string Notes { get; set; }
    }
}
