// File: Pages/Account/Register.cshtml.cs

using BudgetBuddy.Data;
using BudgetBuddy.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace BudgetBuddy.Pages.Account
{
    /// <summary>
    /// Page model for handling user registration functionality.
    /// Manages the user registration process including validation, account creation,
    /// and automatic setup of default user resources.
    /// </summary>
    public class RegisterModel : PageModel
    {
        // Dependency Injection: Services required for user management and registration
        private readonly SignInManager<User> _signInManager; // Handles user sign-in operations
        private readonly UserManager<User> _userManager; // Manages user creation and operations
        private readonly IUserStore<User> _userStore; // Provides user storage abstraction
        private readonly FinancyContext _context; // Database context for custom entity operations
        private readonly ILogger<RegisterModel> _logger; // Provides logging capabilities

        /// <summary>
        /// Initializes a new instance of the RegisterModel class.
        /// Dependency Injection provides all required services for user registration.
        /// </summary>
        /// <param name="userManager">Service for managing user operations</param>
        /// <param name="userStore">Service for user storage operations</param>
        /// <param name="signInManager">Service for handling user sign-in</param>
        /// <param name="context">Database context for financial data</param>
        /// <param name="logger">Service for logging registration events</param>
        public RegisterModel(
            UserManager<User> userManager,
            IUserStore<User> userStore,
            SignInManager<User> signInManager,
            FinancyContext context,
            ILogger<RegisterModel> logger)
        {
            _userManager = userManager;
            _userStore = userStore;
            _signInManager = signInManager;
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Gets or sets the input model bound to the registration form.
        /// Uses [BindProperty] to automatically map form data to this property.
        /// Initialized with new instance to avoid null reference exceptions.
        /// </summary>
        [BindProperty] // Attribute: Binds form data to this property on POST requests
        public InputModel Input { get; set; } = new(); // Initialize with new instance

        /// <summary>
        /// Gets or sets the return URL for redirecting after successful registration.
        /// Used to redirect users back to their original requested page or dashboard.
        /// </summary>
        public string ReturnUrl { get; set; } = string.Empty; // Initialize with empty string

        /// <summary>
        /// Gets or sets temporary success messages that persist between requests.
        /// Used to display registration success feedback to the user.
        /// </summary>
        [TempData] // Attribute: Data persists only for the next request
        public string SuccessMessage { get; set; } = string.Empty; // Initialize with empty string

        /// <summary>
        /// Input model class that represents the data submitted in the registration form.
        /// Contains validation attributes for client-side and server-side validation.
        /// </summary>
        public class InputModel
        {
            /// <summary>
            /// Gets or sets the user's full name.
            /// Required field with length validation between 2 and 100 characters.
            /// </summary>
            [Required(ErrorMessage = "Full name is required")] // Validation: Field must not be empty
            [Display(Name = "Full Name")] // UI Display: Sets the label text for this field
            [StringLength(100, ErrorMessage = "Full name must be between {2} and {1} characters long", MinimumLength = 2)] // Length validation
            public string FullName { get; set; } = string.Empty; // Initialize with empty string

            /// <summary>
            /// Gets or sets the user's email address.
            /// Required field with email format validation.
            /// </summary>
            [Required(ErrorMessage = "Email is required")] // Validation: Field must not be empty
            [EmailAddress(ErrorMessage = "Invalid email address")] // Validation: Must be valid email format
            [Display(Name = "Email")] // UI Display: Sets the label text for this field
            public string Email { get; set; } = string.Empty; // Initialize with empty string

            /// <summary>
            /// Gets or sets the user's password.
            /// Required field with minimum length validation of 6 characters.
            /// DataType.Password for UI masking.
            /// </summary>
            [Required(ErrorMessage = "Password is required")] // Validation: Field must not be empty
            [StringLength(100, ErrorMessage = "Password must be at least {2} and max {1} characters long", MinimumLength = 6)] // Length validation
            [DataType(DataType.Password)] // UI Hint: Renders as password field (masks input)
            [Display(Name = "Password")] // UI Display: Sets the label text for this field
            public string Password { get; set; } = string.Empty; // Initialize with empty string

            /// <summary>
            /// Gets or sets the password confirmation field.
            /// Required field that must match the Password field.
            /// DataType.Password for UI masking.
            /// </summary>
            [Required(ErrorMessage = "Please confirm your password")] // Validation: Field must not be empty
            [DataType(DataType.Password)] // UI Hint: Renders as password field (masks input)
            [Display(Name = "Confirm password")] // UI Display: Sets the label text for this field
            [Compare("Password", ErrorMessage = "Passwords do not match")] // Validation: Must match Password field
            public string ConfirmPassword { get; set; } = string.Empty; // Initialize with empty string
        }

        /// <summary>
        /// Handles GET requests to display the registration page.
        /// Called when user navigates to the registration URL.
        /// </summary>
        /// <param name="returnUrl">The URL to redirect to after successful registration, if provided</param>
        public void OnGet(string? returnUrl = null)
        {
            // Set returnUrl to home page if not provided (null-coalescing assignment)
            ReturnUrl = returnUrl ?? Url.Content("~/");
            
            // Log the page access for analytics and monitoring
            _logger.LogInformation("Registration page loaded");
        }

        /// <summary>
        /// Handles POST requests when the registration form is submitted.
        /// Processes user registration data, creates new user account, and signs in the user.
        /// </summary>
        /// <param name="returnUrl">The URL to redirect to after successful registration</param>
        /// <returns>
        /// IActionResult - Page() if validation fails, Redirect if registration successful
        /// </returns>
        public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
        {
            // Set returnUrl to home page if not provided
            returnUrl ??= Url.Content("~/");
            ReturnUrl = returnUrl; // Store for potential re-display of the form

            // Log the registration attempt for security monitoring
            _logger.LogInformation("Registration POST received");
            
            // Check if model binding worked (Input should not be null due to initialization, but safety check)
            if (Input == null)
            {
                _logger.LogError("Input model is NULL - model binding failed completely");
                ModelState.AddModelError(string.Empty, "Form data is invalid. Please try again.");
                Input = new InputModel(); // Initialize to avoid null reference in the view
                return Page(); // Re-display the form with error
            }

            // Log input values (excluding passwords for security)
            _logger.LogInformation("Input values - FullName: {FullName}, Email: {Email}, Password: [HIDDEN], ConfirmPassword: [HIDDEN]", 
                Input.FullName, Input.Email);

            // Log model state before validation for debugging
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("ModelState is invalid on POST");
                // Log individual model state errors for detailed debugging
                foreach (var key in ModelState.Keys)
                {
                    var state = ModelState[key];
                    if (state?.Errors?.Count > 0)
                    {
                        _logger.LogWarning("ModelState error for {Key}: {Errors}", 
                            key, string.Join(", ", state.Errors.Select(e => e.ErrorMessage)));
                    }
                }
            }

            // Proceed with registration if model validation passes
            if (ModelState.IsValid)
            {
                _logger.LogInformation("Starting registration process for {Email}", Input.Email);

                // ✅ STRICT VALIDATION: Check if email already exists for ANY user
                var existingUser = await _userManager.FindByEmailAsync(Input.Email);
                if (existingUser != null)
                {
                    // Use detailed error message to help user understand the issue
                    ModelState.AddModelError(string.Empty, 
                        $"The email address {Input.Email} is already associated with an existing account. " +
                        "Please sign in using your original authentication method or use a different email address.");
                    _logger.LogWarning("Registration blocked: Email {Email} already exists", Input.Email);
                    return Page(); // Re-display the form with error
                }

                // ✅ VALIDATION: Check if username already exists
                var existingUsername = await _userManager.FindByNameAsync(Input.Email);
                if (existingUsername != null)
                {
                    ModelState.AddModelError(string.Empty, 
                        $"The username {Input.Email} is already taken. Please use a different email address.");
                    _logger.LogWarning("Registration blocked: Username {Email} already exists", Input.Email);
                    return Page(); // Re-display the form with error
                }

                // Create new user object with provided data
                _logger.LogInformation("Creating new user object");
                var user = new User
                {
                    FullName = Input.FullName.Trim(), // Trim whitespace from full name
                    ProfileInitials = GetInitials(Input.FullName), // Generate initials for profile
                    CreatedAt = DateTime.UtcNow // Set creation timestamp in UTC
                };

                try
                {
                    // Set username and email for the user
                    _logger.LogInformation("Setting username and email");
                    await _userStore.SetUserNameAsync(user, Input.Email, CancellationToken.None);
                    user.Email = Input.Email;
                    user.EmailConfirmed = true; // For demo purposes - skip email confirmation

                    // Create the user in the database with the provided password
                    _logger.LogInformation("Creating user in database");
                    var result = await _userManager.CreateAsync(user, Input.Password);

                    // Check if user creation was successful
                    if (result.Succeeded)
                    {
                        _logger.LogInformation("User {Email} created successfully", Input.Email);

                        // Create default account for the user
                        try
                        {
                            _logger.LogInformation("Creating default account for user");
                            var userAccount = new BudgetBuddy.Models.Account
                            {
                                Name = "Main Account",
                                Type = "Checking",
                                Balance = 0,
                                UserId = user.Id // Link account to the newly created user
                            };
                            
                            // Add account to database and save changes
                            _context.Accounts.Add(userAccount);
                            await _context.SaveChangesAsync();
                            _logger.LogInformation("Default account created for user {Email}", Input.Email);
                        }
                        catch (Exception ex)
                        {
                            // Log account creation failure but continue with user registration
                            _logger.LogError(ex, "Failed to create default account for user {Email}", Input.Email);
                            // Continue even if account creation fails - user can create accounts later
                        }

                        // Automatically sign in the user after successful registration
                        _logger.LogInformation("Signing in user after registration");
                        await _signInManager.SignInAsync(user, isPersistent: false);
                        _logger.LogInformation("User {Email} signed in after registration", Input.Email);

                        // Set success message for display (will be shown before redirect)
                        SuccessMessage = "Account created successfully! Redirecting to dashboard...";
                        
                        // Small delay to show success message, then redirect
                        await Task.Delay(2000); // 2 second delay for user to read success message
                        
                        // Redirect to the specified return URL (or home page)
                        return LocalRedirect(returnUrl);
                    }
                    else
                    {
                        // User creation failed - add all errors to ModelState
                        _logger.LogWarning("User creation failed with {ErrorCount} errors", result.Errors.Count());
                        foreach (var error in result.Errors)
                        {
                            ModelState.AddModelError(string.Empty, error.Description);
                            _logger.LogWarning("Registration error for {Email}: {Code} - {Description}", 
                                Input.Email, error.Code, error.Description);
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Log any unexpected exceptions during registration
                    _logger.LogError(ex, "Exception during user registration for {Email}", Input.Email);
                    ModelState.AddModelError(string.Empty, "An error occurred during registration. Please try again.");
                }
            }
            else
            {
                // Model validation failed - log details for debugging
                _logger.LogWarning("Registration model state invalid for {Email}. Error count: {ErrorCount}", 
                    Input.Email, ModelState.ErrorCount);
                
                // Log all validation errors for detailed analysis
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                _logger.LogWarning("Validation errors: {Errors}", string.Join("; ", errors));
            }

            // If we got this far, something failed - redisplay the registration form with errors
            _logger.LogInformation("Registration failed - returning to registration page");
            return Page();
        }

        /// <summary>
        /// Generates profile initials from the user's full name.
        /// Creates a 1-2 character string for use in profile avatars.
        /// </summary>
        /// <param name="fullName">The user's full name</param>
        /// <returns>
        /// String - 1 character if single name, 2 characters if multiple names (first and last initial)
        /// </returns>
        private string GetInitials(string fullName)
        {
            // Handle null or empty names
            if (string.IsNullOrWhiteSpace(fullName)) return "U"; // Default to "U" for User
            
            // Split name by spaces and remove empty entries
            var parts = fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            
            // Single name - use first character
            if (parts.Length == 1) return parts[0][0].ToString().ToUpper();
            
            // Multiple names - use first character of first and last name
            return (parts[0][0].ToString() + parts[^1][0].ToString()).ToUpper();
        }
    }
}