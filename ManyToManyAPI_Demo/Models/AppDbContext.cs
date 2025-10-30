using Microsoft.EntityFrameworkCore;

namespace ManyToManyAPI_Demo.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> Options) : base(Options) { }

        public DbSet<Book> Books { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<BookOrder> BookOrders { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Set identity start value for OrderId
            modelBuilder.Entity<Order>()
                .Property(o => o.OrderId)
                .UseIdentityColumn(seed: 101, increment: 1);

            base.OnModelCreating(modelBuilder);
        }
    }
}
