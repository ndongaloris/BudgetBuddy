// File: Models/SeedData.cs
// ----------------------------------------------------------
// This file defines the SeedData class, which is responsible
// for populating the application's database with default or
// initial data when the app is first run.
//
// Seeding ensures that the system always starts with essential
// reference data (e.g., predefined categories) even if the
// database is newly created or empty.
// ----------------------------------------------------------

using BudgetBuddy.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BudgetBuddy.Models
{
    // The SeedData class is declared as static because it does not
    // maintain any state and only contains a utility method.
    public static class SeedData
    {
        // ----------------------------------------------------------
        // 🔹 Initialize Method
        // ----------------------------------------------------------
        // This asynchronous method seeds the database with
        // initial values if it is empty.
        //
        // It is typically called from Program.cs or during app startup.
        // The IServiceProvider is used to obtain the required
        // database context (FinancyContext) through dependency injection.
        public static async Task Initialize(IServiceProvider serviceProvider)
        {
            // Create a new FinancyContext using the dependency injection container.
            using (var context = new FinancyContext(
                serviceProvider.GetRequiredService<DbContextOptions<FinancyContext>>()))
            {
                // ----------------------------------------------------------
                // Check if the database has already been seeded.
                // If any Category records exist, seeding is skipped.
                // ----------------------------------------------------------
                if (context.Categories.Any())
                {
                    return;   // DB has already been seeded
                }

                // ----------------------------------------------------------
                // Add Default Categories
                // ----------------------------------------------------------
                // These categories represent common spending or income areas
                // and are preloaded into the database for immediate use.
                // Each category includes a color code for visual distinction
                // in charts, dashboards, or reports.
                context.Categories.AddRange(
                    new Category { Name = "House", Color = "#FF6384" },
                    new Category { Name = "Savings", Color = "#36A2EB" },
                    new Category { Name = "Transportation", Color = "#FFCE56" },
                    new Category { Name = "Groceries", Color = "#4BC0C0" },
                    new Category { Name = "Shopping", Color = "#9966FF" },
                    new Category { Name = "Entertainment", Color = "#FF9F40" },
                    new Category { Name = "Income", Color = "#2ecc71" }
                );

                // ----------------------------------------------------------
                // Save the changes asynchronously to commit the new
                // categories into the database.
                // ----------------------------------------------------------
                await context.SaveChangesAsync();
            }
        }
    }
}
