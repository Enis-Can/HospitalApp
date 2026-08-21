using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Domain.Entities
{
    public class Manager : TableEntity
    {
        public Guid UserID { get; set; }
        public string FullName { get; set; }
        public Guid HospitalID { get; set; }
        public Hospital Hospital { get; set; }
    }
}
