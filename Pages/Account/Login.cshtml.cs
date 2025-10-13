// File: Pages/Account/Login.cshtml.cs

using BudgetBuddy.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace BudgetBuddy.Pages.Account
{
    /// <summary>
    /// Page model for the user login page.
    /// Handles both GET requests to display the login form and POST requests to process login attempts.
    /// Integrates with ASP.NET Core Identity for authentication.
    /// </summary>
    public class LoginModel : PageModel
    {
        // Dependency Injection: Services required for authentication and logging
        private readonly SignInManager<User> _signInManager; // Handles user sign-in operations
        private readonly ILogger<LoginModel> _logger; // Provides logging capabilities

        /// <summary>
        /// Initializes a new instance of the LoginModel class.
        /// Dependency Injection provides the required services.
        /// </summary>
        /// <param name="signInManager">Service for handling user sign-in operations</param>
        /// <param name="logger">Service for logging authentication events</param>
        public LoginModel(SignInManager<User> signInManager, ILogger<LoginModel> logger)
        {
            _signInManager = signInManager;
            _logger = logger;
        }

        /// <summary>
        /// Gets or sets the input model bound to the login form.
        /// Uses [BindProperty] to automatically map form data to this property.
        /// Initialized with new instance to avoid null reference exceptions.
        /// </summary>
        [BindProperty] // Attribute: Binds form data to this property on POST requests
        public InputModel Input { get; set; } = new(); // Initialize with new instance

        /// <summary>
        /// Gets or sets the return URL for redirecting after successful login.
        /// Used to redirect users back to their original requested page.
        /// </summary>
        public string ReturnUrl { get; set; } = string.Empty; // Initialize with empty string

        /// <summary>
        /// Gets or sets temporary error messages that persist between requests.
        /// Used to display authentication errors to the user.
        /// </summary>
        [TempData] // Attribute: Data persists only for the next request
        public string ErrorMessage { get; set; } = string.Empty; // Initialize with empty string

        /// <summary>
        /// Input model class that represents the data submitted in the login form.
        /// Contains validation attributes for client-side and server-side validation.
        /// </summary>
        public class InputModel
        {
            /// <summary>
            /// Gets or sets the user's email address for authentication.
            /// Required field with email format validation.
            /// </summary>
            [Required(ErrorMessage = "Email is required")] // Validation: Field must not be empty
            [EmailAddress(ErrorMessage = "Invalid email address")] // Validation: Must be valid email format
            public string Email { get; set; } = string.Empty; // Initialize with empty string

            /// <summary>
            /// Gets or sets the user's password for authentication.
            /// Required field with DataType.Password for UI masking.
            /// </summary>
            [Required(ErrorMessage = "Password is required")] // Validation: Field must not be empty
            [DataType(DataType.Password)] // UI Hint: Renders as password field (masks input)
            public string Password { get; set; } = string.Empty; // Initialize with empty string

            /// <summary>
            /// Gets or sets whether the login should be persisted across browser sessions.
            /// When true, creates a persistent authentication cookie.
            /// </summary>
            [Display(Name = "Remember me?")] // UI Display: Sets the label text for this field
            public bool RememberMe { get; set; } // Defaults to false
        }

        /// <summary>
        /// Handles GET requests to display the login page.
        /// Called when user navigates to the login URL.
        /// </summary>
        /// <param name="returnUrl">The URL to redirect to after successful login, if provided</param>
        public void OnGet(string? returnUrl = null)
        {
            // Check if there's an error message from previous request (e.g., redirected from authorization failure)
            if (!string.IsNullOrEmpty(ErrorMessage))
            {
                // Add the error message to ModelState to display in validation summary
                ModelState.AddModelError(string.Empty, ErrorMessage);
            }

            // Set returnUrl to home page if not provided (null-coalescing assignment)
            returnUrl ??= Url.Content("~/");
            ReturnUrl = returnUrl; // Store for use in the view and POST method
        }

        /// <summary>
        /// Handles POST requests when the login form is submitted.
        /// Processes user credentials and attempts authentication.
        /// </summary>
        /// <param name="returnUrl">The URL to redirect to after successful login</param>
        /// <returns>
        /// IActionResult - Page() if validation fails, Redirect if login successful
        /// </returns>
        public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
        {
            // Set returnUrl to home page if not provided
            returnUrl ??= Url.Content("~/");
            ReturnUrl = returnUrl; // Store for potential re-display of the form

            // Log the login attempt for security monitoring
            _logger.LogInformation("Login POST received for {Email}", Input?.Email);

            // Check if model binding worked (Input should not be null due to initialization, but safety check)
            if (Input == null)
            {
                _logger.LogWarning("Input model is null - model binding failed");
                ModelState.AddModelError(string.Empty, "Invalid form data.");
                return Page(); // Re-display the form with error
            }

            // Validate model state (check data annotations and custom validation)
            if (!ModelState.IsValid)
            {
                // Log validation errors for debugging
                _logger.LogWarning("Model state is invalid. Errors: {Errors}", 
                    string.Join("; ", ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)));
                return Page(); // Re-display the form with validation errors
            }

            try
            {
                _logger.LogInformation("Attempting login for {Email}", Input.Email);

                // Check if user exists in the database
                // This will return null if no user with the provided email exists
                var user = await _signInManager.UserManager.FindByEmailAsync(Input.Email);
                if (user == null)
                {
                    _logger.LogWarning("User with email {Email} not found", Input.Email);
                    // Use generic error message for security (don't reveal whether email exists)
                    ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                    return Page(); // Re-display the form with error
                }

                // Attempt to sign in the user with provided credentials
                var result = await _signInManager.PasswordSignInAsync(
                    Input.Email, Input.Password, Input.RememberMe, lockoutOnFailure: false);

                // Check the result of the sign-in attempt
                if (result.Succeeded)
                {
                    _logger.LogInformation("User {Email} logged in successfully", Input.Email);
                    
                    // ✅ Force a proper redirect to the dashboard after successful login
                    // Using LocalRedirect for security (prevents open redirect attacks)
                    // return LocalRedirect("~/"); // Original home redirect
                    return LocalRedirect("/dashboard"); // Redirect to dashboard
                }
                if (result.IsLockedOut)
                {
                    _logger.LogWarning("User account locked out for {Email}", Input.Email);
                    return RedirectToPage("./Lockout"); // Redirect to lockout page
                }
                else
                {
                    // Password was incorrect but account is not locked out
                    _logger.LogWarning("Invalid password for user {Email}", Input.Email);
                    // Use generic error message for security
                    ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                    return Page(); // Re-display the form with error
                }
            }
            catch (Exception ex)
            {
                // Log the exception for debugging
                _logger.LogError(ex, "Error during login for {Email}", Input.Email);
                // Display generic error message to user (don't expose exception details)
                ModelState.AddModelError(string.Empty, "An error occurred during login.");
                return Page(); // Re-display the form with error
            }
        }
    }
}