using Entity.Concrete;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Concrete
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Entry> Entries { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<EntryCategory> EntryCategories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<EntryCategory>()
                .HasKey(ec => new { ec.EntryId, ec.CategoryId });

            modelBuilder.Entity<EntryCategory>()
                .HasOne(ec => ec.Entry)
                .WithMany(e => e.EntryCategories)
                .HasForeignKey(ec => ec.EntryId);

            modelBuilder.Entity<EntryCategory>()
                .HasOne(ec => ec.Category)
                .WithMany(c => c.EntryCategories)
                .HasForeignKey(ec => ec.CategoryId);
        }
    }
}
