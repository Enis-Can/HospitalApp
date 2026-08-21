using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Domain.Entities
{
    public class Doctor : TableEntity
    {
        public Guid UserID { get; set; }
        public string FullName { get; set; }
        public Guid HospitalID { get; set; }
        public Hospital Hospital { get; set; }
        public Guid DepartmentID { get; set; }
        public Department Department { get; set; }
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}
