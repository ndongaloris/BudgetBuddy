// File: Pages/Account/ExternalLoginConfirmation.cshtml.cs

using BudgetBuddy.Data;
using BudgetBuddy.Models;
using BudgetBuddy.Models.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace BudgetBuddy.Pages.Account
{
    public class ExternalLoginConfirmationModel : PageModel
    {
        private readonly SignInManager<User> _signInManager;
        private readonly UserManager<User> _userManager;
        private readonly FinancyContext _context;
        private readonly ILogger<ExternalLoginConfirmationModel> _logger;

        public ExternalLoginConfirmationModel(SignInManager<User> signInManager, UserManager<User> userManager, FinancyContext context, ILogger<ExternalLoginConfirmationModel> logger)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _context = context;
            _logger = logger;
        }

        [BindProperty]
        public ExternalLoginConfirmationViewModel Input { get; set; } = new();

        public string ReturnUrl { get; set; } = string.Empty;
        public string ProviderDisplayName { get; set; } = string.Empty;
        public string ProfileImageUrl { get; set; } = string.Empty;

        public async Task<IActionResult> OnGetAsync(string? returnUrl = null)
        {
            ReturnUrl = returnUrl ?? Url.Content("~/dashboard");
            var info = await _signInManager.GetExternalLoginInfoAsync();
            if (info == null)
            {
                TempData["ErrorMessage"] = "Error loading external login information.";
                return RedirectToPage("./Login");
            }

            ProviderDisplayName = info.ProviderDisplayName ?? info.LoginProvider;
            
            // Extract email - handle different providers
            Input.Email = info.Principal.FindFirstValue(ClaimTypes.Email) ?? string.Empty;
            
            // For GitHub, we might need to get the email from a different claim
            if (string.IsNullOrEmpty(Input.Email) && info.LoginProvider == "GitHub")
            {
                Input.Email = info.Principal.FindFirstValue("email") ?? string.Empty;
            }

            // Extract name
            Input.FullName = info.Principal.FindFirstValue(ClaimTypes.Name) ?? string.Empty;
            
            // For GitHub, name might be in a different format
            if (string.IsNullOrEmpty(Input.FullName) && info.LoginProvider == "GitHub")
            {
                Input.FullName = info.Principal.FindFirstValue("login") ?? string.Empty;
            }

            // Extract profile image
            Input.ProfileImageUrl = info.Principal.FindFirstValue("picture") ??
                                   info.Principal.FindFirstValue("avatar_url") ?? string.Empty;

            ProfileImageUrl = Input.ProfileImageUrl;

            _logger.LogInformation("External login confirmation for {Email} from {Provider}", 
                Input.Email, info.LoginProvider);

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
        {
            returnUrl ??= Url.Content("~/dashboard");

            if (!ModelState.IsValid)
                return Page();

            var info = await _signInManager.GetExternalLoginInfoAsync();
            if (info == null)
            {
                ModelState.AddModelError(string.Empty, "Error loading external login information during confirmation.");
                return Page();
            }

            // ✅ STRICT VALIDATION: Check if email already exists for ANY user
            var existingUser = await _userManager.FindByEmailAsync(Input.Email);
            if (existingUser != null)
            {
                // Check if this existing user already has this external login
                var userLogins = await _userManager.GetLoginsAsync(existingUser);
                var hasThisLogin = userLogins.Any(l => l.LoginProvider == info.LoginProvider && l.ProviderKey == info.ProviderKey);
                
                if (hasThisLogin)
                {
                    // User already has this external login - just sign them in
                    await _signInManager.SignInAsync(existingUser, false);
                    _logger.LogInformation("User {Email} signed in with existing {Provider} login", Input.Email, info.LoginProvider);
                    return LocalRedirect(returnUrl);
                }
                else
                {
                    // ✅ CRITICAL: Email exists but with different provider - show error
                    ModelState.AddModelError(string.Empty, 
                        $"The email address {Input.Email} is already associated with an existing account. " +
                        "Please sign in using your original authentication method or use a different email address.");
                    _logger.LogWarning("Registration blocked: Email {Email} already exists with different provider", Input.Email);
                    return Page();
                }
            }

            // ✅ VALIDATION: Check if username already exists
            var existingUsername = await _userManager.FindByNameAsync(Input.Email);
            if (existingUsername != null)
            {
                ModelState.AddModelError(string.Empty, 
                    $"The username {Input.Email} is already taken. Please use a different email address.");
                _logger.LogWarning("Registration blocked: Username {Email} already exists", Input.Email);
                return Page();
            }

            // ✅ Create new user only if all validations pass
            var user = new User
            {
                UserName = Input.Email,
                Email = Input.Email,
                FullName = Input.FullName.Trim(),
                ProfileInitials = GetInitials(Input.FullName),
                ProfileImageUrl = Input.ProfileImageUrl,
                CreatedAt = DateTime.UtcNow
            };

            var result = await _userManager.CreateAsync(user);
            if (result.Succeeded)
            {
                // Add external login to the new user
                var addLoginResult = await _userManager.AddLoginAsync(user, info);
                if (addLoginResult.Succeeded)
                {
                    // Create default account
                    _context.Accounts.Add(new BudgetBuddy.Models.Account
                    {
                        Name = "Main Account",
                        Type = "Checking",
                        Balance = 0,
                        UserId = user.Id
                    });

                    await _context.SaveChangesAsync();
                    
                    // Sign in the new user
                    await _signInManager.SignInAsync(user, false);
                    _logger.LogInformation("New external user {Email} created with {Provider}", Input.Email, info.LoginProvider);
                    return LocalRedirect(returnUrl);
                }
                else
                {
                    // Failed to add external login - delete the user and show error
                    await _userManager.DeleteAsync(user);
                    foreach (var error in addLoginResult.Errors)
                        ModelState.AddModelError(string.Empty, error.Description);
                    return Page();
                }
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);
            
            return Page();
        }

        private string GetInitials(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return "U";
            var parts = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            return parts.Length == 1 ? parts[0][0].ToString().ToUpper() : (parts[0][0].ToString() + parts[^1][0].ToString()).ToUpper();
        }
    }
}