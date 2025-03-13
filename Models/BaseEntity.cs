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
        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; } = false;
        public int CreatedById { get; set; }// = 5;
        public DateTime CreatedDate { get; set; }// = DateTime.Now;
        public int? UpdatedById { get; set; }
        public DateTime? UpdatedDate { get; set; }

    }
}
