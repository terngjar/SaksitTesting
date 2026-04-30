using Microsoft.EntityFrameworkCore;

namespace SaksitTest.Server
{
    public class ProjectDbContext : DbContext
    {
        public ProjectDbContext(DbContextOptions<ProjectDbContext> options) : base(options) { }

        // No DbSet here, tables will be created dynamically
    }
}