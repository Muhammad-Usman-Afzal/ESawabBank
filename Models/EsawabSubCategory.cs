using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    public class EsawabSubCategory : BaseEntity
    {
        public int CatId { get; set; }
        //public EsawabCategory Cat { get; set; } = new EsawabCategory();
        public string SubCatName { get; set; }
    }
}
