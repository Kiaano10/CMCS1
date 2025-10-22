using CMCS1.Data;
using CMCS1.Models;
using Microsoft.EntityFrameworkCore;
using System;

public static class TestDbContextFactory
{
    public static ApplicationDbContext Create()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()) // unique DB for each test
            .Options;

        var context = new ApplicationDbContext(options);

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
}

