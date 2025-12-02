using Microsoft.AspNetCore.Identity;

namespace Human.Models.Entities
{
    public class ApplicationUser:IdentityUser
    {
        public string? AvatarUrl { get; set; }  // رابط الصورة
        public DateTime JoinedDate { get; set; } = DateTime.UtcNow;
        public bool NotifyOnNewContact { get; set; } = true;    
        public bool NotifyOnNewDonation { get; set; } = true;    
        public bool NotifyOnNewVolunteer { get; set; } = true;
    }
}

