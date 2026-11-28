using Microsoft.EntityFrameworkCore;
using PMAET_server.Models;

namespace PMAET_server.Data
{
    // This class manages the connection to the DB
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // This tells EF Core: "I have a table called Inventories"
        // public DbSet<InventoryItem> InventoryItems { get; set; }
        // public DbSet<StockTransaction> StockTransactions { get; set; }
        // public DbSet<LowStockRule> LowStockRules { get; set; }
        // public DbSet<ShoppingListItem> ShoppingListItems { get; set; }
        // new table 
        public DbSet<Household> Households { get; set; }
        public DbSet<Inventory> Inventories { get; set; }
        public DbSet<Label> Labels  { get; set; }
        public DbSet<User> Users  { get; set; }
        public DbSet<Product> Products  { get; set; }
        public DbSet<HouseholdMember> HouseholdMembers  { get; set; }
        public DbSet<ShoppingList> ShoppingLists  { get; set; }
        public DbSet<InventoryProduct> InventoryProducts { get; set; }
        public DbSet<ProductLabel> ProductLabels { get; set; }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Product>()
                .HasAlternateKey(p => new { p.HouseholdId, p.Id });

            modelBuilder.Entity<Inventory>()
                .HasAlternateKey(i => new { i.HouseholdId, i.Id });

            modelBuilder.Entity<InventoryProduct>(entity =>
            {
                entity.HasIndex(ip => new { ip.ProductId, ip.InventoryId })
                    .IsUnique();

                entity.HasOne(ip => ip.Product)
                    .WithMany()
                    .HasForeignKey(ip => new { ip.HouseholdId, ip.ProductId })
                    .HasPrincipalKey(p => new { p.HouseholdId, p.Id });

                entity.HasOne(ip => ip.Inventory)
                    .WithMany()
                    .HasForeignKey(ip => new { ip.HouseholdId, ip.InventoryId })
                    .HasPrincipalKey(i => new { i.HouseholdId, i.Id });
            });
            modelBuilder.Entity<InventoryProduct>()
                .Property(rule => rule.MinimumQuantity)
                .HasPrecision(18, 3);


            modelBuilder.Entity<User>()
                .HasIndex(h => h.NormalizedEmail)
                .IsUnique();

            modelBuilder.Entity<ShoppingList>()
                .HasKey(h => new { h.HouseholdId, h.Id });


            modelBuilder.Entity<HouseholdMember>()
                .HasKey(member => new { member.UserId, member.HouseholdId });

            modelBuilder.Entity<HouseholdMember>()
                .HasOne(member => member.User)
                .WithMany()
                .HasForeignKey(member => member.UserId);

            modelBuilder.Entity<HouseholdMember>()
                .HasOne(member => member.Household)
                .WithMany()
                .HasForeignKey(member => member.HouseholdId);

            modelBuilder.Entity<lable>()
    .HasAlternateKey(label => new { label.HouseholdId, label.Id });

    modelBuilder.Entity<Product>()
        .HasAlternateKey(product => new { product.HouseholdId, product.Id });

    modelBuilder.Entity<ProductLabel>(entity =>
    {
        // This is the primary key: each product can only have the label once.
        entity.HasKey(productLabel => new
        {
            productLabel.ProductId,
            productLabel.LabelId
        });

        entity.HasOne(productLabel => productLabel.Household)
            .WithMany()
            .HasForeignKey(productLabel => productLabel.HouseholdId);

        entity.HasOne(productLabel => productLabel.Product)
            .WithMany()
            .HasForeignKey(productLabel => new
            {
                productLabel.HouseholdId,
                productLabel.ProductId
            })
            .HasPrincipalKey(product => new
            {
                product.HouseholdId,
                product.Id
            });

        entity.HasOne(productLabel => productLabel.Label)
            .WithMany()
            .HasForeignKey(productLabel => new
            {
                productLabel.HouseholdId,
                productLabel.LabelId
            })
            .HasPrincipalKey(label => new
            {
                label.HouseholdId,
                label.Id
            });

        entity.HasOne(productLabel => productLabel.AssignedByUser)
            .WithMany()
            .HasForeignKey(productLabel => productLabel.AssignedByUserId);
    });
        }
    }
}