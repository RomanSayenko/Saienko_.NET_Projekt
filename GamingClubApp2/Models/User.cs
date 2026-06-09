using Microsoft.AspNetCore.Identity;

namespace GamingClubApp2.Models
{
    public class User : IdentityUser
    {
        public ICollection<Reservation> Reservations { get; set; }
        public ICollection<News> News { get; set; }
    }
}
