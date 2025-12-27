using Microsoft.EntityFrameworkCore;
using PET_Saude_areas.Models;

namespace PET_Saude_areas.Data
{
    public class AreaContext : DbContext
    {
        public AreaContext(DbContextOptions<AreaContext> options)
            : base(options)
        {
        }

        public DbSet<Area> Areas { get; set; }
    }
}
