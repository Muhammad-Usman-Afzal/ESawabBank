using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    public class Lawahikeen : BaseEntity
    {
        public required string FullName { get; set; }
        public required string Gender { get; set; }
        public required string Relation { get; set; }
        public DateTime? DoD { get; set; }
    }
}
