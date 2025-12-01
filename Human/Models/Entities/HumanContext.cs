using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Human.Models.Entities
{
    public class HumanContext: IdentityDbContext<ApplicationUser>
    {
        public HumanContext(DbContextOptions options) : base(options)
        {



        }
    }
}
