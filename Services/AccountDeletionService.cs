
// File: Services/AccountDeletionService.cs

using BudgetBuddy.Data;
using BudgetBuddy.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BudgetBuddy.Services
{
    public class AccountDeletionService
    {
        private readonly FinancyContext _context;
        private readonly UserManager<User> _userManager;
        private readonly ILogger<AccountDeletionService> _logger;

        public AccountDeletionService(
            FinancyContext context,
            UserManager<User> userManager,
            ILogger<AccountDeletionService> logger)
        {
            _context = context;
            _userManager = userManager;
            _logger = logger;
        }

        // In AccountDeletionService.cs - Update the method to find user properly

        public async Task<bool> DeleteUserAccountAsync(string userId)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            
            try
            {
                _logger.LogInformation("Starting account deletion for user {UserId}", userId);

                // Find user by ID - this should work
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)
                {
                    _logger.LogWarning("User {UserId} not found for deletion", userId);
                    return false;
                }

                _logger.LogInformation("Found user {Email} for deletion", user.Email);

                // 1. Delete user's transactions
                var transactions = await _context.Transactions
                    .Where(t => t.UserId == userId)
                    .ToListAsync();
                
                if (transactions.Any())
                {
                    _context.Transactions.RemoveRange(transactions);
                    await _context.SaveChangesAsync();
                    _logger.LogInformation("Deleted {Count} transactions for user {UserId}", transactions.Count, userId);
                }

                // 2. Delete user's accounts
                var accounts = await _context.Accounts
                    .Where(a => a.UserId == userId)
                    .ToListAsync();
                
                if (accounts.Any())
                {
                    _context.Accounts.RemoveRange(accounts);
                    await _context.SaveChangesAsync();
                    _logger.LogInformation("Deleted {Count} accounts for user {UserId}", accounts.Count, userId);
                }

                // 3. Delete user's external logins (if any)
                var logins = await _userManager.GetLoginsAsync(user);
                foreach (var login in logins)
                {
                    var result = await _userManager.RemoveLoginAsync(user, login.LoginProvider, login.ProviderKey);
                    if (!result.Succeeded)
                    {
                        _logger.LogWarning("Failed to remove external login {Provider} for user {UserId}", login.LoginProvider, userId);
                    }
                }

                // 4. Finally delete the user
                var deleteResult = await _userManager.DeleteAsync(user);
                if (deleteResult.Succeeded)
                {
                    await transaction.CommitAsync();
                    _logger.LogInformation("Successfully deleted user account {UserId}", userId);
                    return true;
                }
                else
                {
                    await transaction.RollbackAsync();
                    _logger.LogError("Failed to delete user {UserId}: {Errors}", 
                        userId, string.Join(", ", deleteResult.Errors.Select(e => e.Description)));
                    return false;
                }
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "Exception occurred while deleting user account {UserId}", userId);
                return false;
            }
        }
    }
}