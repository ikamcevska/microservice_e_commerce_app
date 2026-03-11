using Common.Logging;
using DiscountService.Exceptions;
using DiscountService.Handlers;
using DiscountService.Repositories;
using DiscountService.Services;
using Serilog;
using System.Reflection;


var builder = WebApplication.CreateBuilder(args);
var assemblies = new Assembly[]
{

   Assembly.GetExecutingAssembly(), typeof(CreateDiscountHandler).Assembly
};
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(assemblies));
builder.Services.AddScoped<IDiscountRepository, DiscountRepository>();
builder.Services.AddGrpc();

builder.Host.UseSerilog(Common.Logging.Logging.ConfigureLogger);

builder.Services.AddHttpContextAccessor();
var app = builder.Build();
app.UseMiddleware<CorrelationIdMiddleware>();

app.MigrateDatabase<Program>();
app.UseRouting();
app.UseEndpoints(endpoints =>
{
    endpoints.MapGrpcService<DiscountServiceService>();
});