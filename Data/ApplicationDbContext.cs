using Microsoft.EntityFrameworkCore;
using PF_LAB3_BSIT31A1_Ian_Corpuz.Models;

namespace PF_LAB3_BSIT31A1_Ian_Corpuz.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Card> Cards { get; set; }
    }
}
