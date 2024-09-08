using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    public class EssaleSawab : BaseEntity
    {
        public int EsawabId { get; set; }
        public EsawabDetails Esawab { get; set; }
        public int Qty { get; set; }
        public new int CreatedById { get; set; }
        public AppUsers? CreatedBy { get; set; }

    }
}
