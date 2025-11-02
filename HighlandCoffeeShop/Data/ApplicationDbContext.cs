using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using HighlandCoffeeShop.Models;
using Microsoft.AspNetCore.Identity;

namespace HighlandCoffeeShop.Data
{
    // Thêm IdentityRole để hỗ trợ phân quyền
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser, IdentityRole, string>

    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Store> Stores { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Cấu hình cho Order.Total
            modelBuilder.Entity<Order>()
                .Property(o => o.Total)
                .HasPrecision(18, 2);

            // Cấu hình cho các thuộc tính decimal khác
            modelBuilder.Entity<Product>()
                .Property(p => p.Price)
                .HasPrecision(18, 2);

            modelBuilder.Entity<OrderItem>()
                .Property(oi => oi.Price)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Product>()
                .Property(p => p.PriceS)
                .HasPrecision(18, 2);
            modelBuilder.Entity<Product>()
                .Property(p => p.PriceM)
                .HasPrecision(18, 2);
            modelBuilder.Entity<Product>()
                .Property(p => p.PriceL)
                .HasPrecision(18, 2);

        }
    }
}
