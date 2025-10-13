// File: BudgetBuddy/Models/ViewModels/AddExpenseViewModel.cs

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BudgetBuddy.Models.ViewModels
{
    /// <summary>
    /// ViewModel for adding new expense transactions in the BudgetBuddy application.
    /// This class is used to capture user input for expenses and provide dropdown options
    /// for categories and accounts in the UI.
    /// Separates the data entry model from the domain model for better validation and user experience.
    /// </summary>
    public class AddExpenseViewModel
    {
        /// <summary>
        /// Gets or sets the transaction identifier.
        /// Used for editing existing transactions (0 for new transactions).
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the description of the expense transaction.
        /// Required field with custom error message for validation feedback.
        /// Examples: "Groceries", "Electric Bill", "Dinner Out"
        /// </summary>
        [Required(ErrorMessage = "Description is required")] // Validation: Field must not be empty
        public string Description { get; set; } = string.Empty; // Initialize with empty string

        /// <summary>
        /// Gets or sets the amount of the expense transaction.
        /// Required field that must be a positive value greater than 0.
        /// Uses range validation to ensure amount is not zero or negative.
        /// </summary>
        [Required(ErrorMessage = "Amount is required")] // Validation: Field must not be empty
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0")] // Validation: Must be positive
        public decimal Amount { get; set; }

        /// <summary>
        /// Gets or sets the date when the expense occurred.
        /// Required field with default value set to current date/time.
        /// Pre-populated with current date for user convenience.
        /// </summary>
        [Required(ErrorMessage = "Date is required")] // Validation: Field must not be empty
        public DateTime Date { get; set; } = DateTime.Now; // Default to current date/time

        /// <summary>
        /// Gets or sets the category identifier for the expense.
        /// Required field that links the expense to a specific category.
        /// This value corresponds to the selected category from the dropdown.
        /// </summary>
        [Required(ErrorMessage = "Category is required")] // Validation: Must select a category
        public int CategoryId { get; set; }

        /// <summary>
        /// Gets or sets the account identifier for the expense.
        /// Required field that links the expense to a specific account.
        /// This value corresponds to the selected account from the dropdown.
        /// </summary>
        [Required(ErrorMessage = "Account is required")] // Validation: Must select an account
        public int AccountId { get; set; }

        // Dropdown options - These collections populate the dropdown lists in the UI

        /// <summary>
        /// Gets or sets the list of available categories for the dropdown.
        /// Populated by the controller and used to display category options in the view.
        /// Initialized as empty list to avoid null reference exceptions.
        /// </summary>
        public List<Category> Categories { get; set; } = new List<Category>();

        /// <summary>
        /// Gets or sets the list of available accounts for the dropdown.
        /// Populated by the controller and used to display account options in the view.
        /// Initialized as empty list to avoid null reference exceptions.
        /// </summary>
        public List<Account> Accounts { get; set; } = new List<Account>();
    }
}