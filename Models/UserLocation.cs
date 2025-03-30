using System.ComponentModel.DataAnnotations.Schema;

namespace Models
{
    [NotMapped]
    public class UserLocation : BaseEntity
    {
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
    }
}
