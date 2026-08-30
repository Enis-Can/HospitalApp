using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Application.DTOs.Doctor
{
    public class DoctorListDto : ListDtoBase
    {
        public Guid HospitalId { get; set; }
        public string HospitalName { get; set; }
        public string DepartmentName { get; set; }
    }
}
