using Microsoft.EntityFrameworkCore;
using Task.Domain.Entities;

namespace Task.Infrastructure
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<AssetData> Assets { get; set; }
        public DbSet<Appointment> Appointments { get; set; }

    }
}
