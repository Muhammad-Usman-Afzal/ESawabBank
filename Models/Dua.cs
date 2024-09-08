using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    public class Dua : BaseEntity
    {
        public string DuaFor { get; set; }
        public string DuaSubject { get; set; }
        public string DuaDetails { get; set; }
    }
}
