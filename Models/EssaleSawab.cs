using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    public class EssaleSawab : BaseEntity
    {
        public required int EsawabId { get; set; }
        public required EsawabDetails EsawabIdb { get; set; }
        public required int Qty { get; set; }
        public new required int CreatedById { get; set; }
        public required AppUsers CreatedBy { get; set; }

    }
}
