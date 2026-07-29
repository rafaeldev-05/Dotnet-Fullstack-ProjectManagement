using ActionFlow.Application;
using ActionFlow.Domain;
using ActionFlow.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace ActionFlow.IntegrationTests;

public sealed class PostgreSqlPersistenceTests
{
    [Fact]
    public async Task Xmin_detects_optimistic_concurrency_conflicts()
    {
        var connection = RequireConnection();
        var organization = new Organization
        {
            Name = $"Concurrency {Guid.NewGuid():N}",
            Slug = $"concurrency-{Guid.NewGuid():N}"
        };

        await using (var setup = CreateContext(connection, Guid.Empty))
        {
            setup.Organizations.Add(organization);
            await setup.SaveChangesAsync();
        }

        try
        {
            await using var first = CreateContext(connection, Guid.Empty);
            await using var second = CreateContext(connection, Guid.Empty);
            var firstCopy = await first.Organizations.SingleAsync(x => x.Id == organization.Id);
            var secondCopy = await second.Organizations.SingleAsync(x => x.Id == organization.Id);

            firstCopy.Name = "First writer";
            await first.SaveChangesAsync();
            secondCopy.Name = "Stale writer";

            await Assert.ThrowsAsync<DbUpdateConcurrencyException>(
                () => second.SaveChangesAsync());
        }
        finally
        {
            await using var cleanup = CreateContext(connection, Guid.Empty);
            var row = await cleanup.Organizations.SingleAsync(x => x.Id == organization.Id);
            cleanup.Organizations.Remove(row);
            await cleanup.SaveChangesAsync();
        }
    }

    [Fact]
    public async Task Organization_filter_isolates_projects()
    {
        var connection = RequireConnection();
        var organizationA = new Organization
        {
            Name = $"Tenant A {Guid.NewGuid():N}",
            Slug = $"tenant-a-{Guid.NewGuid():N}"
        };
        var organizationB = new Organization
        {
            Name = $"Tenant B {Guid.NewGuid():N}",
            Slug = $"tenant-b-{Guid.NewGuid():N}"
        };
        var projectA = NewProject(organizationA.Id, "A");
        var projectB = NewProject(organizationB.Id, "B");

        await using (var setup = CreateContext(connection, Guid.Empty))
        {
            setup.AddRange(organizationA, organizationB, projectA, projectB);
            await setup.SaveChangesAsync();
        }

        try
        {
            await using var tenantA = CreateContext(connection, organizationA.Id);
            await using var tenantB = CreateContext(connection, organizationB.Id);

            Assert.Equal([projectA.Id], await tenantA.Projects.Select(x => x.Id).ToListAsync());
            Assert.Equal([projectB.Id], await tenantB.Projects.Select(x => x.Id).ToListAsync());
        }
        finally
        {
            await using var cleanup = CreateContext(connection, Guid.Empty);
            cleanup.RemoveRange(await cleanup.ProjectSet.IgnoreQueryFilters()
                .Where(x => x.Id == projectA.Id || x.Id == projectB.Id).ToListAsync());
            cleanup.RemoveRange(await cleanup.Organizations
                .Where(x => x.Id == organizationA.Id || x.Id == organizationB.Id).ToListAsync());
            await cleanup.SaveChangesAsync();
        }
    }

    private static Project NewProject(Guid organizationId, string suffix) => new()
    {
        OrganizationId = organizationId,
        Code = $"TEST-{suffix}-{Guid.NewGuid():N}",
        Name = $"Isolation project {suffix}"
    };

    private static ActionFlowDbContext CreateContext(string connection, Guid organizationId)
    {
        var options = new DbContextOptionsBuilder<ActionFlowDbContext>()
            .UseNpgsql(connection)
            .Options;
        return new ActionFlowDbContext(options, new TestOrganization(organizationId));
    }

    private static string RequireConnection() =>
        Environment.GetEnvironmentVariable("ACTIONFLOW_TEST_CONNECTION_STRING")
        ?? throw new InvalidOperationException(
            "ACTIONFLOW_TEST_CONNECTION_STRING is required for PostgreSQL integration tests.");

    private sealed class TestOrganization(Guid id) : ICurrentOrganization
    {
        public Guid Id { get; } = id;
    }
}
