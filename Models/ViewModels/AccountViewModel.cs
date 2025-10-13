// File: Models/ViewModels/AccountViewModel.cs
// ----------------------------------------------------------
// This file defines the AccountViewModel class, which serves as
// a data transfer object (DTO) between the UI (e.g., forms or pages)
// and the backend controller logic.
//
// ViewModels are specifically designed for user input and data display,
// providing validation and formatting rules without exposing
// full domain entities directly to the UI.
// ----------------------------------------------------------

using System.ComponentModel.DataAnnotations;

namespace BudgetBuddy.Models.ViewModels
{
    // The AccountViewModel class represents user-facing account data
    // (e.g., used in forms for creating or editing financial accounts).
    // It includes validation attributes to ensure data integrity and
    // user-friendly error messages in the interface.
    public class AccountViewModel
    {
        // ----------------------------------------------------------
        // 🔹 Id Property
        // ----------------------------------------------------------
        // Unique identifier for the account.
        // Typically used for editing or deleting existing records.
        public int Id { get; set; }

        // ----------------------------------------------------------
        // 🔹 Name Property
        // ----------------------------------------------------------
        // The descriptive name of the account (e.g., "Savings Account",
        // "Cash Wallet", or "Business Checking").
        // Marked as required to ensure users cannot create an account
        // without specifying a name.
        [Required(ErrorMessage = "Account name is required")]
        public string Name { get; set; } = string.Empty;

        // ----------------------------------------------------------
        // 🔹 Type Property
        // ----------------------------------------------------------
        // Defines the type of account (e.g., "Bank", "Cash", "Credit Card").
        // The Required attribute ensures that the user selects or enters
        // a valid type before submission.
        [Required(ErrorMessage = "Account type is required")]
        public string Type { get; set; } = string.Empty;

        // ----------------------------------------------------------
        // 🔹 Balance Property
        // ----------------------------------------------------------
        // Stores the current account balance.
        // Uses a validation range to prevent negative values
        // from being submitted through the form.
        [Range(0, double.MaxValue, ErrorMessage = "Balance cannot be negative")]
        public decimal Balance { get; set; } = 0;
    }
}
