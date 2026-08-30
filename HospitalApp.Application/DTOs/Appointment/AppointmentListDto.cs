using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Application.DTOs.Appointment
{
    public class AppointmentListDto
    {
        public Guid Id { get; set; }
        public string? PatientName { get; set; }
        public string? DoctorName { get; set; }
        public string DepartmentName { get; set; }
        public string HospitalName { get; set; }
        public string City { get; set; }
        public string District { get; set; }
        public string Status { get; set; }
        public DateTime Date { get; set; }
    }
}
