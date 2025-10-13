// File: BudgetBuddy/Models/ViewModels/AddIncomeViewModel.cs

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BudgetBuddy.Models.ViewModels
{
    /// <summary>
    /// ViewModel for adding new income transactions in the BudgetBuddy application.
    /// This class is used to capture user input for income entries and provide dropdown options
    /// for categories and accounts in the UI.
    /// Separates the data entry model from the domain model for better validation and user experience.
    /// </summary>
    public class AddIncomeViewModel
    {
        /// <summary>
        /// Gets or sets the transaction identifier.
        /// Used for editing existing income transactions (0 for new transactions).
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the description of the income transaction.
        /// Required field with custom error message for validation feedback.
        /// Examples: "Salary", "Freelance Work", "Investment Dividends", "Bonus"
        /// </summary>
        [Required(ErrorMessage = "Description is required")] // Validation: Field must not be empty
        public string Description { get; set; } = string.Empty; // Initialize with empty string

        /// <summary>
        /// Gets or sets the amount of the income transaction.
        /// Required field that must be a positive value greater than 0.
        /// Uses range validation to ensure amount is not zero or negative.
        /// Represents money coming into the account.
        /// </summary>
        [Required(ErrorMessage = "Amount is required")] // Validation: Field must not be empty
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0")] // Validation: Must be positive
        public decimal Amount { get; set; }

        /// <summary>
        /// Gets or sets the date when the income was received.
        /// Required field with default value set to current date/time.
        /// Pre-populated with current date for user convenience.
        /// </summary>
        [Required(ErrorMessage = "Date is required")] // Validation: Field must not be empty
        public DateTime Date { get; set; } = DateTime.Now; // Default to current date/time

        /// <summary>
        /// Gets or sets the category identifier for the income.
        /// Required field that links the income to a specific category.
        /// This value corresponds to the selected income category from the dropdown.
        /// Examples: Salary, Bonus, Investment Income, etc.
        /// </summary>
        [Required(ErrorMessage = "Category is required")] // Validation: Must select a category
        public int CategoryId { get; set; }

        /// <summary>
        /// Gets or sets the account identifier where the income will be deposited.
        /// Required field that links the income to a specific account.
        /// This value corresponds to the selected account from the dropdown.
        /// Examples: Checking Account, Savings Account, etc.
        /// </summary>
        [Required(ErrorMessage = "Account is required")] // Validation: Must select an account
        public int AccountId { get; set; }

        // Dropdown options - These collections populate the dropdown lists in the UI

        /// <summary>
        /// Gets or sets the list of available income categories for the dropdown.
        /// Populated by the controller and used to display category options in the view.
        /// Typically includes categories like: Salary, Bonus, Investment, Gift, etc.
        /// Initialized as empty list to avoid null reference exceptions.
        /// </summary>
        public List<Category> Categories { get; set; } = new List<Category>();

        /// <summary>
        /// Gets or sets the list of available accounts for the dropdown.
        /// Populated by the controller and used to display account options in the view.
        /// Users select which account will receive the income deposit.
        /// Initialized as empty list to avoid null reference exceptions.
        /// </summary>
        public List<Account> Accounts { get; set; } = new List<Account>();
    }
}