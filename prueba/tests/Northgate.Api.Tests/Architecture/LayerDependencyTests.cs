using Microsoft.AspNetCore.Mvc;
using Northgate.Api.Modules.Quotes;
using Northgate.Application.Quotes.Create;
using Northgate.Domain.Quotes;
using Northgate.Infrastructure;
using Xunit;

namespace Northgate.Api.Tests.Architecture;

public sealed class LayerDependencyTests
{
    [Fact]
    public void Domain_and_application_do_not_reference_http_or_database_providers()
    {
        foreach (var assembly in new[] { typeof(Quote).Assembly, typeof(CreateQuoteHandler).Assembly })
        {
            var names = assembly.GetReferencedAssemblies().Select(value => value.Name!).ToArray();
            Assert.DoesNotContain(names, name => name.StartsWith("Microsoft.", StringComparison.Ordinal));
            Assert.DoesNotContain("Northgate.Api", names);
            Assert.DoesNotContain("Northgate.Infrastructure", names);
            Assert.DoesNotContain(names, name => name.StartsWith("Npgsql", StringComparison.Ordinal));
        }
    }

    [Fact]
    public void Infrastructure_does_not_persist_or_reference_api_contracts()
    {
        var names = typeof(DependencyInjection).Assembly.GetReferencedAssemblies().Select(value => value.Name!).ToArray();
        Assert.DoesNotContain("Northgate.Api", names);
        Assert.Contains("Northgate.Application", names);
        Assert.Contains("Northgate.Domain", names);
    }

    [Fact]
    public void Api_controllers_have_no_provider_dependency()
    {
        var assembly = typeof(QuotesController).Assembly;
        Assert.DoesNotContain(assembly.GetReferencedAssemblies(), name => name.Name is "Microsoft.Data.Sqlite" or "Npgsql");
        foreach (var type in assembly.GetTypes().Where(type => !type.IsAbstract && typeof(ControllerBase).IsAssignableFrom(type)))
            foreach (var parameter in type.GetConstructors().SelectMany(constructor => constructor.GetParameters()))
                Assert.StartsWith("Northgate.Application", parameter.ParameterType.Namespace!);
    }
}
