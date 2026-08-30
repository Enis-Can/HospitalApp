using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Application.DTOs.Doctor
{
    public class DoctorEditDto
    {
        public Guid Id { get; set; }
        public string Email { get; set; }
        public string FullName { get; set; }
        public Guid DepartmentId { get; set; }
        public Guid HospitalId { get; set; }
    }
}
