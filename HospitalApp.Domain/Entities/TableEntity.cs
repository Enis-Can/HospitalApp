using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Domain.Entities
{
    public class TableEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();
    }
}
