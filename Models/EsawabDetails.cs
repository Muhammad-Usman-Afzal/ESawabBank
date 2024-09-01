using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    public class EsawabDetails : BaseEntity
    {
        public required string Name { get; set; }
        public Category Category { get; set; }
        public SubCategory SubCategory { get; set; }
    }

    public enum Category
    {
        Quran=1,
        Wazaif,
        SilsilaAsbaq
    }
    public enum SubCategory
    {
        Quran = 1,
        Para,
        Surah,
        Rukoo,
        Manzil,
        Kalma,
        Durood,
        Ayat,
        Dua,
        Naqshbandia,
        Chishtia,
        Qadria,
        Soharwardia
    }

}
