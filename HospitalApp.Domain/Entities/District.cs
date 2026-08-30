using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Domain.Entities
{
    public class District : TableEntity
    {
        public string Name { get; set; }
        public Guid CityId { get; set; }
        public City City { get; set; }
        public ICollection<Hospital> Hospitals { get; set; } = new List<Hospital>();
    }
}
