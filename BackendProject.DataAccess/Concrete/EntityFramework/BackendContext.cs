using BackendProject.Entities.Concrete;
using Microsoft.EntityFrameworkCore;

namespace BackendProject.DataAccess.Concrete.EntityFramework
{
    public class BackendContext:DbContext
    {
        public BackendContext(DbContextOptions<BackendContext> options):base(options){}

        public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(150);
                entity.Property(e => e.Price).HasColumnType("decimal(18,2)");
            });
        }
        
    }
}