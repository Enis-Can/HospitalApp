using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Application.DTOs.Department
{
    public class DepartmentListDto : ListDtoBase
    {
        public int? HospitalCount { get; set; }
    }
}
