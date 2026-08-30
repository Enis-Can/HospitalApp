using HospitalApp.Application.DTOs.Department;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Application.DTOs.Hospital
{
    public class HospitalListDto : ListDtoBase
    {
        public string? DistrictName { get; set; }
        public string? CityName { get; set; }
        public List<DepartmentListDto>? Departments { get; set; }
    }
}
