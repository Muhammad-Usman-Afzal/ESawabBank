using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    public class UserTask : BaseEntity
    {
        public required string TastTitle { get; set; }
        public string? TastDetail { get; set; }
        public TimeOnly? TastAlertTime { get; set; }
        public bool IsMonRep { get; set; }
        public bool IsTueRep { get; set; }
        public bool IsWedRep { get; set; }
        public bool IsThuRep { get; set; }
        public bool IsFriRep { get; set; }
        public bool IsSatRep { get; set; }
        public bool IsSunRep { get; set; }
        public bool? IsReminder { get; set; }
        public DateOnly? ReminderDate { get; set; }

    }
}
