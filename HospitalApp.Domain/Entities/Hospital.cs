using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Domain.Entities
{
    public class Hospital : TableEntity
    {
        public string Name { get; set; }
        public Guid DistrictId { get; set; }
        public District District { get; set; }
        public ICollection<Doctor> Doctors { get; set; } = new List<Doctor>();
        public ICollection<Department> Departments { get; set; } = new List<Department>();
    }
}
