using Microsoft.EntityFrameworkCore;
using PoultryFarmAPI.Domain.Entities;

namespace PoultryFarmAPI.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options): base(options) {}
        public DbSet<Farm> Farms { get; set; }
        public DbSet<Cattle> Cattles { get; set; }
        public DbSet<Expenses> Expenses { get; set; }
        public DbSet<MilkProduction> MilkProductions { get; set; }
        public DbSet<MilkSale> MilkSales { get; set; }
        public DbSet<Staff> Users { get; set; }
        public DbSet<Credential> Credentials { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Farm>()
                .HasData(
                    new Farm { 
                        Id = 1, 
                        Location = "Suntherland", 
                        Name = "XYZ Farms", 
                        OwnerName = "Xin-Yin-Zin"
                    }
                );
        }



        public override int SaveChanges()
        {
            var entities = ChangeTracker.Entries<BaseEntity>();
            foreach (var entity in entities)
            {
                if (entity.State == EntityState.Added)
                {
                    entity.Entity.CreatedAt = DateTime.UtcNow;
                }
            }
            return base.SaveChanges();
        }


        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var entities = ChangeTracker.Entries<BaseEntity>();
            foreach (var entity in entities)
            {
                if (entity.State == EntityState.Added)
                {
                    entity.Entity.CreatedAt = DateTime.UtcNow;
                }
            }
            return await base.SaveChangesAsync(cancellationToken);
        }
    }
}
