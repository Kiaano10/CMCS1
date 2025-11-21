using CMCS1.Data;
using CMCS1.Models;
using Microsoft.EntityFrameworkCore;
using System;

public static class TestDbContextFactory
{
    public static ApplicationDbContext Create()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()) // Unique DB per test
            .Options;

        var context = new ApplicationDbContext(options);

        // Ensure DB is created
        context.Database.EnsureCreated();

        // Seed test data
        context.MonthlyClaims.Add(new MonthlyClaim
        {
            Id = 1,
            LecturerId = "lecturer1",
            Month = 10,
            Year = 2025,
            HoursWorked = 40,
            HourlyRate = 50,
            Notes = "Test claim",
            Status = ClaimStatus.Submitted,
            SubmittedAt = DateTime.UtcNow
        });

        context.SaveChanges();
        return context;
    }

    public static void Destroy(ApplicationDbContext context)
    {
        context.Database.EnsureDeleted();
        context.Dispose();
    }
}
