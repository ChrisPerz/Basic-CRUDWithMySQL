using DotNetEnv;
using Microsoft.EntityFrameworkCore;

namespace Models
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Product> Products { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            Env.Load();
            var conn = Env.GetString("PRODUCTDB_CONN")
                       ?? Environment.GetEnvironmentVariable("PRODUCTDB_CONN")
                       ?? "server=localhost;database=ProductDB;user=root;password=password";

            optionsBuilder.UseMySql(conn, new MySqlServerVersion(new Version(8, 0, 26)));
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>(entity =>
            {
                entity.Property(p => p.Name).IsRequired().HasMaxLength(50);
                entity.Property(p => p.Price).IsRequired().HasPrecision(10, 2);
            });
        }

    }
}