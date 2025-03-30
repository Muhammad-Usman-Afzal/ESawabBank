namespace Models
{
    public class Countries : BaseEntity
    {
        public string CountryCode { get; set; }
        public string CountryName { get; set; }
        public string FlagUrl { get; set; }
        public string ContactPattern { get; set; }
    }
}
