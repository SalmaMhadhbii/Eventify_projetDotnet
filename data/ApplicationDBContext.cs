
using Eventify_projetDotnet.Models;
using Microsoft.EntityFrameworkCore;

namespace Eventify_projetDotnet.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Event> Events { get; set; }
    }
}
