// BudgetBuddy/Models/Transaction.cs

using System;
using System.ComponentModel.DataAnnotations;

namespace BudgetBuddy.Models
{
    /// <summary>
    /// Represents a financial transaction in the BudgetBuddy application.
    /// Transactions can be either income or expenses and are linked to
    /// a specific user, category, and account.
    /// </summary>
    public class Transaction
    {
        /// <summary>
        /// Gets or sets the unique identifier for the transaction.
        /// This is the primary key in the database.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the description of the transaction.
        /// This is a required field that describes what the transaction is for.
        /// Examples: "Grocery Shopping", "Salary Deposit", "Electric Bill"
        /// </summary>
        [Required] // Data annotation: This field is required and cannot be null or empty
        public string Description { get; set; } = string.Empty; // Initialize with empty string

        /// <summary>
        /// Gets or sets the monetary amount of the transaction.
        /// This is a required field and is stored as currency.
        /// Positive values typically represent income, negative values represent expenses.
        /// </summary>
        [Required] // Data annotation: This field is required
        [DataType(DataType.Currency)] // Data annotation: Specifies that this is a currency field
        public decimal Amount { get; set; }

        /// <summary>
        /// Gets or sets the date when the transaction occurred.
        /// This is a required field and is stored in UTC format in the database.
        /// </summary>
        [Required] // Data annotation: This field is required
        public DateTime Date { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this transaction is income or expense.
        /// True = Income (money coming in), False = Expense (money going out).
        /// This helps in categorizing and reporting financial activities.
        /// </summary>
        public bool IsIncome { get; set; } // True for income, False for expense

        // Foreign keys - These create relationships to other entities

        /// <summary>
        /// Gets or sets the foreign key that links this transaction to a specific user.
        /// This is a required field - every transaction must be associated with a user.
        /// </summary>
        [Required] // Data annotation: This field is required
        public string UserId { get; set; } = string.Empty; // Initialize with empty string

        /// <summary>
        /// Gets or sets the foreign key that links this transaction to a specific category.
        /// This is a required field - every transaction must be categorized.
        /// Examples: Food, Transportation, Entertainment, Salary, etc.
        /// </summary>
        [Required] // Data annotation: This field is required
        public int CategoryId { get; set; }

        /// <summary>
        /// Gets or sets the foreign key that links this transaction to a specific account.
        /// This is a required field - every transaction must be associated with an account.
        /// Examples: Checking Account, Savings Account, Credit Card, etc.
        /// </summary>
        [Required] // Data annotation: This field is required
        public int AccountId { get; set; }

        // Navigation properties - These enable Entity Framework to load related entities

        /// <summary>
        /// Gets or sets the navigation property to the User who owns this transaction.
        /// The null-forgiving operator (!) tells the compiler this won't be null after initialization.
        /// </summary>
        public User User { get; set; } = null!; // Navigation to User entity

        /// <summary>
        /// Gets or sets the navigation property to the Category of this transaction.
        /// The null-forgiving operator (!) tells the compiler this won't be null after initialization.
        /// </summary>
        public Category Category { get; set; } = null!; // Navigation to Category entity

        /// <summary>
        /// Gets or sets the navigation property to the Account associated with this transaction.
        /// The null-forgiving operator (!) tells the compiler this won't be null after initialization.
        /// </summary>
        public Account Account { get; set; } = null!; // Navigation to Account entity
    }
}