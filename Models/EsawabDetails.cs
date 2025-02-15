using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    public class EsawabDetails : BaseEntity
    {
        public string Name { get; set; }
        public int SubCatId { get; set; }
        //public EsawabSubCategory SubCat { get; set; }
        public int CatId { get; set; }
        //public EsawabCategory Cat { get; set; }
    }
}
