using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Application.DTOs.Patient
{
    public class PatientListDto : ListDtoBase
    {
        public DateTime DateOfBirth { get; set; }
        public string Email { get; set; }
    }
}
