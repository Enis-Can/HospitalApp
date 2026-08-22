using HospitalApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Application.Common
{
    public class AuthenticationResult : ResultBase
    {
        public Guid? UserID { get; set; }
        public string? Role { get; set; }
    }
}
