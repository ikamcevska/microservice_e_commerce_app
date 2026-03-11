using Microsoft.EntityFrameworkCore;
using IdentityService.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;    

namespace IdentityService.Data
{
    public class AppIdentityDbContext: IdentityDbContext<ApplicationUser>
    {
        public AppIdentityDbContext(DbContextOptions<AppIdentityDbContext> options) : base(options)
        {

        }
    }
}
