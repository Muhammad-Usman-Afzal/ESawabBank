using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    public class BaseEntity
    {
        public int Id { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
        public int CreatedById { get; set; }
        public DateTime CreatedByDatetime { get; set; } = DateTime.Now;
        public int UpdatedById { get; set; }
        public DateTime UpdatedByDatetime { get; set; }

    }
}
