using Microsoft.EntityFrameworkCore;
using PetPrep.Models;

namespace PetPrep.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Pet> Pets { get; set; } = default!;
    }
}
