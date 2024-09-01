using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    public class Dua : BaseEntity
    {
        public required string DuaFor { get; set; }
        public required string DuaSubject { get; set; }
        public required string DuaDetails { get; set; }
    }
}
