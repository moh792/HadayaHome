using HadayaModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
namespace Data
{
    public class HadayaDbContext : IdentityDbContext<Customer>
    {
        public HadayaDbContext(DbContextOptions<HadayaDbContext> options) : base(options)
        {
        }

        public DbSet<Product> products{get;set;}
        public DbSet<Order> orders {get; set;}
        public DbSet<CartItems> carItems {get; set;}
        public DbSet<Customer> customers {get; set;}

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Product>().HasIndex(p=>p.ProductId).IsUnique();

            modelBuilder.Entity<Order>()
            .HasOne(o=>o.customer)
            .WithMany(c=>c.orders)
            .HasForeignKey(o=>o.customerId)
            .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CartItems>()
            .HasOne(ci=>ci.order)
            .WithMany(o=>o.cartItems)
            .HasForeignKey(ci=>ci.OrderId)
            .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CartItems>()
            .HasOne(ci=>ci.product)
            .WithMany()
            .HasForeignKey(ci=>ci.ProductId)
            .OnDelete(DeleteBehavior.Cascade);
        }

    }
}