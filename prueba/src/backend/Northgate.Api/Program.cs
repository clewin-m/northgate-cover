using System.Globalization;
using Northgate.Api.Common.Errors;
using Northgate.Api.Composition;
using Northgate.Infrastructure;

if (await HealthProbe.HandleAsync(args)) return;
CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddBackend();
var app = builder.Build();
app.Services.InitializePersistence();
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.MapControllers();
app.MapOpenApi();
app.Run();

public partial class Program;
