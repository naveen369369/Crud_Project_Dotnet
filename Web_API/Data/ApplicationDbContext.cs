using Microsoft.EntityFrameworkCore;
using Web_API.Model;

namespace Web_API.Data
{
    public class ApplicationDbContext :DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options):base(options)
        {

        }

        public DbSet<Country> Countries { get; set; }

        public DbSet<DetailsDto> Details { get; set; }
    }
}
