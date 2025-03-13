using System.ComponentModel.DataAnnotations.Schema;

namespace Models
{
    public class AppUsers : BaseEntity
    {
        //Basic Information
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Gender { get; set; }
        public DateTime? DOB { get; set; }
        public int? Age { get; set; }
        
        //Contact information
        public string Email { get; set; }
        public string Contact { get; set; }
        public string Password { get; set; }
        [NotMapped]
        public string BearerToken { get; set; }

        //Qulification
        public bool? IsHafiz { get; set; }
        public bool? IsAcademicEdu { get; set; }

        //Other information
        public string Country { get; set; }
        public string State { get; set; }
        public string City { get; set; }
        public string Area { get; set; }
        public string Address { get; set; }
        public string BloodGroup { get; set; }
        public string Ocupation { get; set; }
        public bool? Ismarred { get; set; }
        public string UserCode { get; set; }

        //User Ranking and refferal 
        public bool IsReffered { get; set; }
        public int? points { get; set; }
        public string Position { get; set; }

        //Relation Entity or forign key

        public List<Lawahikeen> Lawahikeens { get; set; }
        public List<Dua> Duas { get; set; }
        public List<UserTask> UserTasks { get; set; }
        public List<SawabRequest> sawabRequests { get; set; }

        //public List<Mentor> Lawahiqeens { get; set; }
        //public List<Job> Lawahiqeens { get; set; }
        //public List<Acadmy> Lawahiqeens { get; set; }
        //public List<ReffrelUser> Lawahiqeens { get; set; }

    }
}
