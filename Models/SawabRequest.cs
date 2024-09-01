using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    public class SawabRequest : BaseEntity
    {
        public required string RequestPourpose { get; set; }
        public required string BeneficiaryName { get; set; }
        public required string Relation { get; set; }
        public required DateTime EventDate { get; set; }


    }
}
