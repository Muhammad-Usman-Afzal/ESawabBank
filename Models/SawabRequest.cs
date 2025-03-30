using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    public class SawabRequest : BaseEntity
    {
        public string RequestPourpose { get; set; }
        public string BeneficiaryName { get; set; }
        public string Relation { get; set; }
        public string Details { get; set; }
        public DateTime EventDate { get; set; }
        public bool isRecived { get; set; } = false;

    }
}
