using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Northgate.Api.Common.Errors;
using Northgate.Api.Common.Serialization;
using Northgate.Application.Policies.Get;
using Northgate.Application.Policies.Endorsement;
using Northgate.Application.Policies.Cancellation;
using Northgate.Application.Policies.Search;
using Northgate.Application.Policies.Issuance;
using Northgate.Application.Quotes.Create;
using Northgate.Application.Quotes.Get;
using Northgate.Application.Quotes.Review;
using Northgate.Application.Shared;
using Northgate.Application.System;
using Northgate.Domain.Quotes.Review;
using Northgate.Domain.Shared;
using Northgate.Infrastructure;

namespace Northgate.Api.Composition;

internal static class BackendServices
{
    public static IServiceCollection AddBackend(this IServiceCollection services)
    {
        services.ConfigureHttpJsonOptions(options => ApiJson.Configure(options.SerializerOptions));
        services.AddControllers().AddJsonOptions(options => ApiJson.Configure(options.JsonSerializerOptions));
        services.Configure<ApiBehaviorOptions>(options =>
        {
            options.SuppressMapClientErrors = true;
            options.InvalidModelStateResponseFactory = ApiProblemFactory.InvalidModelState;
        });
        services.AddOpenApi();
        services.AddSingleton<TimeProvider>(TimeProvider.System);
        services.AddSingleton<ICurrentAgent, DemoAgent>();
        services.AddSingleton(provider =>
        {
            var settings = provider.GetRequiredService<IConfiguration>();
            return new ReviewPolicy(settings["Review:RuleId"] ?? "high-value-v1",
                Money.Exact(decimal.Parse(settings["Review:Threshold"] ?? "500000.00", CultureInfo.InvariantCulture)));
        });
        services.AddScoped<CreateQuoteHandler>();
        services.AddScoped<GetQuoteHandler>();
        services.AddScoped<ReviewQuoteHandler>();
        services.AddScoped<IssuePolicyHandler>();
        services.AddScoped<GetPolicyHandler>();
        services.AddScoped<EndorsePolicyHandler>();
        services.AddScoped<CancelPolicyHandler>();
        services.AddScoped<SearchPoliciesHandler>();
        services.AddScoped<GetApplicationContextHandler>();
        services.AddSqliteInfrastructure(provider => provider.GetRequiredService<IConfiguration>()["Database:Path"] ?? "data/northgate.db");
        return services;
    }
}
