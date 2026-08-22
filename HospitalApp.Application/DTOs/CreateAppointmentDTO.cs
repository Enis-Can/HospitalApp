using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Application.DTOs
{
    public class CreateAppointmentDTO
    {
        public DateTime Date { get; set; }
        public int Duration { get; set; }
        public Guid PatientID { get; set; }
        public Guid DoctorID { get; set; }
        public Guid DepartmentID { get; set; }
        public Guid HospitalID { get; set; }
        public string Notes { get; set; }
    }
}
