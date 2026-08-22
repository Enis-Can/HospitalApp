using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Application.DTOs
{
    public class GetAppointmentDTO
    {
        public string PatientName { get; set; }
        public string DoctorName { get; set; }
        public string DepartmentName { get; set; }
        public string HospitalName { get; set; }
        public string Date { get; set; }
        public string Duration { get; set; }
    }
}
