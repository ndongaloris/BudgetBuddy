// File: Data/FinancyContext.cs

using Microsoft.EntityFrameworkCore;
using BudgetBuddy.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace BudgetBuddy.Data
{
    /// <summary>
    /// Represents the database context for the BudgetBuddy application.
    /// Inherits from IdentityDbContext to include ASP.NET Core Identity functionality.
    /// Manages database operations for Users, Transactions, Categories, and Accounts.
    /// </summary>
    public class FinancyContext : IdentityDbContext<User>
    {
        /// <summary>
        /// Initializes a new instance of the FinancyContext class.
        /// </summary>
        /// <param name="options">The options to be used by the DbContext</param>
        public FinancyContext(DbContextOptions<FinancyContext> options)
            : base(options) { }

        // DbSet properties represent database tables
        /// <summary>
        /// Gets or sets the Transactions table in the database.
        /// Used to perform CRUD operations on Transaction entities.
        /// </summary>
        public DbSet<Transaction> Transactions { get; set; }

        /// <summary>
        /// Gets or sets the Categories table in the database.
        /// Used to perform CRUD operations on Category entities.
        /// </summary>
        public DbSet<Category> Categories { get; set; }

        /// <summary>
        /// Gets or sets the Accounts table in the database.
        /// Used to perform CRUD operations on Account entities.
        /// </summary>
        public DbSet<Account> Accounts { get; set; }

        /// <summary>
        /// Configures the model that was discovered by convention from the entity types.
        /// This method is called when the model for a derived context is being created.
        /// </summary>
        /// <param name="modelBuilder">The builder being used to construct the model for this context</param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Call the base IdentityDbContext OnModelCreating to configure Identity tables
            base.OnModelCreating(modelBuilder);

            // 🔹 Always store DateTime as UTC
            // This ensures consistent DateTime storage across the application
            // Converts all DateTime properties to UTC before storing in database
            // Converts back to UTC when reading from database
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                foreach (var property in entityType.GetProperties()
                    .Where(p => p.ClrType == typeof(DateTime) || p.ClrType == typeof(DateTime?)))
                {
                    property.SetValueConverter(new ValueConverter<DateTime, DateTime>(
                        v => v.Kind == DateTimeKind.Utc ? v : v.ToUniversalTime(), // Convert to UTC when storing
                        v => DateTime.SpecifyKind(v, DateTimeKind.Utc))); // Ensure DateTimeKind is UTC when reading
                }
            }

            // Configure the relationship between Transaction and User entities
            // A Transaction belongs to one User, and a User can have many Transactions
            // When a User is deleted, all their Transactions are also deleted (Cascade delete)
            modelBuilder.Entity<Transaction>()
                .HasOne(t => t.User)           // Transaction has one User
                .WithMany(u => u.Transactions) // User has many Transactions
                .HasForeignKey(t => t.UserId)  // Foreign key is UserId
                .OnDelete(DeleteBehavior.Cascade); // Delete transactions when user is deleted

            // Configure the relationship between Transaction and Category entities
            // A Transaction belongs to one Category, and a Category can have many Transactions
            // DeleteBehavior.Restrict prevents deleting a Category that has associated Transactions
            modelBuilder.Entity<Transaction>()
                .HasOne(t => t.Category)           // Transaction has one Category
                .WithMany(c => c.Transactions)     // Category has many Transactions
                .HasForeignKey(t => t.CategoryId)  // Foreign key is CategoryId
                .OnDelete(DeleteBehavior.Restrict); // Prevent category deletion if transactions exist

            // Configure the relationship between Transaction and Account entities
            // A Transaction belongs to one Account, and an Account can have many Transactions
            // DeleteBehavior.Restrict prevents deleting an Account that has associated Transactions
            modelBuilder.Entity<Transaction>()
                .HasOne(t => t.Account)           // Transaction has one Account
                .WithMany(a => a.Transactions)    // Account has many Transactions
                .HasForeignKey(t => t.AccountId)  // Foreign key is AccountId
                .OnDelete(DeleteBehavior.Restrict); // Prevent account deletion if transactions exist
        }
    }
}