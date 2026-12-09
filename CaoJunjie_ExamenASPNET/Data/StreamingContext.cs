using Microsoft.EntityFrameworkCore;
using Streaming.Models;

namespace Streaming.Data
{
    public class StreamingContext : DbContext
    {
        public StreamingContext(DbContextOptions<StreamingContext> options) : base(options) { }

        public DbSet<Canal> Canals { get; set; }
        public DbSet<Emissio> Emissions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Emissio>()
                .HasOne(e => e.Canal)
                .WithMany(c => c.Emissions)
                .HasForeignKey("CanalID")
                .IsRequired();
        }
    }
}
