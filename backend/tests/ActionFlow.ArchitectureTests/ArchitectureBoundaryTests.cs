using System.Reflection;
using ActionFlow.Api.Controllers;
using ActionFlow.Application;
using ActionFlow.Domain;
using ActionFlow.Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace ActionFlow.ArchitectureTests;

public sealed class ArchitectureBoundaryTests
{
    private static readonly Assembly Domain = typeof(Entity).Assembly;
    private static readonly Assembly Application = typeof(IActionFlowDb).Assembly;
    private static readonly Assembly Infrastructure = typeof(ActionFlowDbContext).Assembly;
    private static readonly Assembly Api = typeof(AuthController).Assembly;

    [Fact]
    public void Domain_has_no_forbidden_project_references() =>
        AssertNoReferences(Domain, "ActionFlow.Application", "ActionFlow.Infrastructure", "ActionFlow.Api", "ActionFlow.Worker");

    [Fact]
    public void Application_only_references_Domain_among_internal_projects() =>
        AssertNoReferences(Application, "ActionFlow.Infrastructure", "ActionFlow.Api", "ActionFlow.Worker");

    [Fact]
    public void Infrastructure_does_not_reference_Api() =>
        AssertNoReferences(Infrastructure, "ActionFlow.Api");

    [Fact]
    public void Domain_does_not_reference_AspNetCore() =>
        Assert.DoesNotContain(Domain.GetReferencedAssemblies(), x => x.Name!.StartsWith("Microsoft.AspNetCore"));

    [Fact]
    public void Application_does_not_reference_EntityFrameworkCore() =>
        Assert.DoesNotContain(Application.GetReferencedAssemblies(), x => x.Name!.StartsWith("Microsoft.EntityFrameworkCore"));

    [Fact]
    public void Controllers_do_not_depend_on_concrete_DbContext()
    {
        var violations = ControllerTypes()
            .Where(type => type.GetConstructors().SelectMany(x => x.GetParameters())
                .Any(x => x.ParameterType == typeof(ActionFlowDbContext)))
            .Select(x => x.FullName)
            .ToArray();

        Assert.Empty(violations);
    }

    [Fact]
    public void Application_contracts_do_not_expose_domain_entities()
    {
        var entities = Domain.GetTypes().Where(x => typeof(Entity).IsAssignableFrom(x)).ToHashSet();
        var violations = Application.GetExportedTypes()
            .Where(x => x.Namespace == "ActionFlow.Application"
                && (x.Name.EndsWith("Dto") || x.Name.EndsWith("Request") || x.Name.EndsWith("Response")))
            .SelectMany(type => type.GetProperties().Select(property => (type, property)))
            .Where(x => ContainsEntity(x.property.PropertyType, entities))
            .Select(x => $"{x.type.FullName}.{x.property.Name}")
            .ToArray();

        Assert.Empty(violations);
    }

    [Fact]
    public void Controllers_delegate_through_application_abstractions()
    {
        var violations = ControllerTypes()
            .Where(type => !type.GetConstructors().SelectMany(x => x.GetParameters())
                .Any(x => x.ParameterType.Assembly == Application))
            .Select(x => x.FullName)
            .ToArray();

        Assert.Empty(violations);
    }

    private static IEnumerable<Type> ControllerTypes() => Api.GetTypes()
        .Where(x => !x.IsAbstract && typeof(ControllerBase).IsAssignableFrom(x));

    private static bool ContainsEntity(Type type, HashSet<Type> entities)
    {
        if (entities.Contains(type))
            return true;
        return type.IsGenericType && type.GetGenericArguments().Any(x => ContainsEntity(x, entities));
    }

    private static void AssertNoReferences(Assembly assembly, params string[] forbidden)
    {
        var references = assembly.GetReferencedAssemblies().Select(x => x.Name).ToHashSet();
        Assert.DoesNotContain(forbidden, references.Contains);
    }
}
