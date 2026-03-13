using backend.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace backend.Datas
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // DbSets for models
        public DbSet<Item> Items { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<Game> Games { get; set; }
        public DbSet<Magazine> Magazines { get; set; }
        public DbSet<Film> Films { get; set; }
        public DbSet<Music> Musics { get; set; }
        public DbSet<BorrowedItem> BorrowedItems { get; set; }
        public DbSet<WishlistItem> WishlistItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 1. Configure the base Entity
            var itemEntity = modelBuilder.Entity<Item>();

            // 2. Concurrency Token (RowVersion)
            itemEntity.Property(i => i.RowVersion)
                      .IsRowVersion();

            // 3. Inheritance (TPH)
            itemEntity.HasDiscriminator<string>("ItemType")
                      .HasValue<Book>("Book")
                      .HasValue<Game>("Game")
                      .HasValue<Magazine>("Magazine")
                      .HasValue<Film>("Film")
                      .HasValue<Music>("Music");

            // 4. Check Constraint
            itemEntity.ToTable(t => t.HasCheckConstraint("CK_Item_AvailableCopies_Limit", "[AvailableCopies] <= [TotalCopies]"));


            // Configure Relationships for BorrowedItem
            modelBuilder.Entity<BorrowedItem>()
                .HasOne(bi => bi.User)
                .WithMany(u => u.BorrowedItems)
                .HasForeignKey(bi => bi.UserId);

            modelBuilder.Entity<BorrowedItem>()
                .HasOne(bi => bi.Item)
                .WithMany(i => i.BorrowedItems)
                .HasForeignKey(bi => bi.ItemId);

            // Configure Relationships for WishlistItem
            modelBuilder.Entity<WishlistItem>()
                .HasOne(wi => wi.User)
                .WithMany(u => u.Wishlist)
                .HasForeignKey(wi => wi.UserId);

            modelBuilder.Entity<WishlistItem>()
                .HasOne(wi => wi.Item)
                .WithMany(i => i.WishlistItems)
                .HasForeignKey(wi => wi.ItemId);
        }
    }
}