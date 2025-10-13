// File: Pages/Account/Logout.cshtml.cs

using BudgetBuddy.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BudgetBuddy.Pages.Account
{
    /// <summary>
    /// Page model for handling user logout functionality.
    /// Provides both GET request for displaying the logout page
    /// and POST requests for executing the logout process.
    /// </summary>
    public class LogoutModel : PageModel
    {
        // Dependency Injection: Services required for sign-out and logging
        private readonly SignInManager<User> _signInManager; // Handles user sign-out operations
        private readonly ILogger<LogoutModel> _logger; // Provides logging capabilities for audit trail

        /// <summary>
        /// Initializes a new instance of the LogoutModel class.
        /// Dependency Injection provides the required services.
        /// </summary>
        /// <param name="signInManager">Service for handling user sign-out operations</param>
        /// <param name="logger">Service for logging logout events</param>
        public LogoutModel(SignInManager<User> signInManager, ILogger<LogoutModel> logger)
        {
            _signInManager = signInManager;
            _logger = logger;
        }

        /// <summary>
        /// Handles GET requests to display the logout confirmation page.
        /// This method shows the logout page with a loading spinner
        /// while the JavaScript automatically submits the logout form.
        /// </summary>
        public void OnGet()
        {
            // This will display the logout page with the spinner
            // The actual logout is triggered by JavaScript auto-submitting the form
            // This creates a better user experience with visual feedback
        }

        /// <summary>
        /// Handles POST requests for the logout action.
        /// This method is called when the hidden form is auto-submitted by JavaScript.
        /// Performs the actual user sign-out and redirects to home page.
        /// </summary>
        /// <returns>
        /// IActionResult - LocalRedirect to home page after successful logout
        /// </returns>
        public async Task<IActionResult> OnPostLogoutAsync()
        {
            // Check if user is currently signed in before attempting logout
            if (_signInManager.IsSignedIn(User))
            {
                // Perform the sign-out operation
                // This clears the authentication cookie and signs the user out
                await _signInManager.SignOutAsync();
                
                // Log the logout event for security auditing
                _logger.LogInformation("User logged out.");
            }
            else
            {
                // User was not signed in, but we still log the attempt
                _logger.LogInformation("Logout attempted for non-authenticated user.");
            }

            // Redirect to home page after logout
            // Using LocalRedirect for security (prevents open redirect attacks)
            return LocalRedirect("~/");
        }

        /// <summary>
        /// Handles POST requests for canceling the logout action.
        /// Provides an alternative handler if logout cancellation is needed.
        /// Currently redirects to home page same as successful logout.
        /// </summary>
        /// <returns>
        /// IActionResult - LocalRedirect to home page
        /// </returns>
        public IActionResult OnPostCancel()
        {
            // Redirect to home page if logout is canceled
            // This provides flexibility for future UI enhancements
            return LocalRedirect("~/");
        }
    }
}