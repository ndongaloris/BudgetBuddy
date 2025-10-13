// File: BudgetBuddy/Models/Account.cs

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BudgetBuddy.Models
{
    /// <summary>
    /// Represents a financial account in the BudgetBuddy application.
    /// Accounts can be of various types (Checking, Savings, Credit Card, etc.)
    /// and are associated with a specific user and their transactions.
    /// </summary>
    public class Account
    {
        /// <summary>
        /// Gets or sets the unique identifier for the account.
        /// This is the primary key in the database.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the name of the account.
        /// This is a required field and will be displayed as "Account Name" in the UI.
        /// </summary>
        [Required] // Data annotation: This field is required and cannot be null or empty
        [Display(Name = "Account Name")] // Specifies the display name for UI elements
        public string Name { get; set; } = string.Empty; // Initialize with empty string to avoid null references

        /// <summary>
        /// Gets or sets the type of account.
        /// Examples: Checking, Savings, Credit Card, Investment, etc.
        /// This is a required field and will be displayed as "Account Type" in the UI.
        /// </summary>
        [Required] // Data annotation: This field is required
        [Display(Name = "Account Type")] // Specifies the display name for UI elements
        public string Type { get; set; } = string.Empty; // Initialize with empty string

        /// <summary>
        /// Gets or sets the current balance of the account.
        /// Stored as currency with 2 decimal places in the database.
        /// Default value is 0 when a new account is created.
        /// </summary>
        [DataType(DataType.Currency)] // Data annotation: Specifies that this is a currency field
        [Column(TypeName = "decimal(18,2)")] // Database column type: decimal with 18 total digits and 2 decimal places
        public decimal Balance { get; set; } = 0; // Initialize with 0 for new accounts

        // Foreign key to User
        /// <summary>
        /// Gets or sets the foreign key that links this account to a specific user.
        /// This creates a relationship between Account and User entities.
        /// The question mark (?) indicates this can be null, but typically it should be set.
        /// </summary>
        public string? UserId { get; set; }

        // Navigation properties
        /// <summary>
        /// Gets or sets the navigation property to the User who owns this account.
        /// This enables lazy loading of the related User entity.
        /// </summary>
        public User? User { get; set; }

        /// <summary>
        /// Gets or sets the collection of transactions associated with this account.
        /// This represents a one-to-many relationship: one account can have many transactions.
        /// Initialized as an empty list to avoid null reference exceptions.
        /// </summary>
        public List<Transaction> Transactions { get; set; } = new List<Transaction>();
        
        // File: Models/Account.cs
// Add these properties to your existing Account class:

/// <summary>
/// Gets or sets the date and time when the account was created.
/// Automatically set to the current UTC time when the account is first created.
/// </summary>
public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

/// <summary>
/// Gets or sets the date and time when the account was last updated.
/// Automatically updated to the current UTC time whenever the account is modified.
/// </summary>
public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}