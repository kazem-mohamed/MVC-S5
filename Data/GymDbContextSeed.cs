using Microsoft.EntityFrameworkCore;
using MVC_S2.Models;

namespace MVC_S2.Data;

public static class GymDbContextSeed
{
    public static async Task InitializeAsync(GymDbContext context)
    {
        await context.Database.EnsureCreatedAsync();

        if (await context.Plans.AnyAsync())
        {
            return;
        }

        context.Plans.AddRange(
            new Plan
            {
                Name = "Basic Plan",
                Description = "Access to the gym floor and standard equipment.",
                DurationDays = 30,
                Price = 750,
                IsActive = true
            },
            new Plan
            {
                Name = "Premium Plan",
                Description = "Gym access plus group classes and trainer support.",
                DurationDays = 90,
                Price = 1900,
                IsActive = true
            },
            new Plan
            {
                Name = "Annual Plan",
                Description = "Full gym access for twelve months.",
                DurationDays = 365,
                Price = 6500,
                IsActive = true
            });

        await context.SaveChangesAsync();
    }
}
