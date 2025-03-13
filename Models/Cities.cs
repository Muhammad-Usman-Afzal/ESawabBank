namespace Models
{
    public class Cities : BaseEntity
    {
        public string CityCode { get; set; }
        public string CityName { get; set; }
        public int CountryId { get; set; }
        public Countries Country { get; set; }
    }
}
