// File: Models/Category.cs
// ----------------------------------------------------------
// This file defines the Category model class, which represents
// an expense or income category (e.g., "Food", "Utilities",
// "Salary") in the BudgetBuddy application.
// Categories help organize transactions for easier reporting
// and analysis.
// ----------------------------------------------------------

namespace BudgetBuddy.Models
{
    // The Category class represents a financial category
    // that groups multiple transactions under a shared label.
    public class Category
    {
        // Primary key: Unique identifier for each category record.
        public int Id { get; set; }

        // Name of the category (e.g., "Groceries", "Transport").
        // Marked as non-nullable with a default empty string to
        // prevent null reference exceptions.
        public string Name { get; set; } = string.Empty;

        // Hex color code or style identifier for UI display.
        // Used to visually distinguish categories in charts
        // or transaction lists (e.g., "#FF5733" for orange).
        public string Color { get; set; } = string.Empty; // For UI display

        // ----------------------------------------------------------
        // 🔹 Navigation Property
        // ----------------------------------------------------------
        // A list of all Transactions associated with this Category.
        // This creates a one-to-many relationship:
        // One Category → Many Transactions.
        // Initialized with an empty list to avoid null references.
        public List<Transaction> Transactions { get; set; } = new List<Transaction>();
    }
}
