using Microsoft.EntityFrameworkCore;
using Moq;
using ProductManagementPanel.Data;
using ProductManagementPanel.Repositories;
using ProductManagementPanel.Services;

namespace ProductManagementPanel.Tests;

/// <summary>
/// Shared helpers for building an isolated in-memory context and the common
/// mocked dependencies. Each context uses a unique database name so tests
/// never share state.
/// </summary>
internal static class TestFactory
{
    public static ApplicationDbContext NewContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase($"pmp-tests-{Guid.NewGuid()}")
            .EnableSensitiveDataLogging()
            .Options;
        return new ApplicationDbContext(options);
    }

    public static Repository<T> Repo<T>(ApplicationDbContext ctx) where T : class => new(ctx);

    public static Mock<ICurrentUserService> CurrentUser(string email = "tester@example.com")
    {
        var mock = new Mock<ICurrentUserService>();
        mock.Setup(x => x.Email).Returns(email);
        mock.Setup(x => x.IsAuthenticated).Returns(true);
        return mock;
    }

    public static Mock<IAuditService> Audit()
    {
        var mock = new Mock<IAuditService>();
        mock.Setup(a => a.LogAsync(It.IsAny<string>(), It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<string?>()))
            .Returns(Task.CompletedTask);
        return mock;
    }
}
