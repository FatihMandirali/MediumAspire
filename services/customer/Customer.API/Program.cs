using System.Reflection;
using Customer.API.Extensions;
using Customer.Application;
using Customer.Application.Abstractions.Services.Order;
using Customer.Application.DTOs.Options;
using Customer.Infrastructure;
using Customer.Infrastructure.Order;
using Customer.Infrastructure.Persistence;
using Microsoft.Extensions.Options;
using OpenTelemetry.Trace;
using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration);

builder.Services.AddEndpoints(Assembly.GetExecutingAssembly());

builder.Services.Configure<ServiceEndpoints>(
    builder.Configuration.GetSection("ServiceEndpoints"));

builder.Services.AddHttpClient<IOrderService, OrderService>((sp, client) =>
{
    client.BaseAddress = new Uri("http://OrderApi");
});

builder.Services.AddSingleton<IConnectionMultiplexer>(sp =>
{
    var configuration = builder.Configuration.GetConnectionString("Redis");
    return ConnectionMultiplexer.Connect(configuration);
});


builder.AddNpgsqlDbContext<AppDbContext>("appdb");

builder.Services.AddOpenTelemetry()
    .WithTracing(tracing =>
    {
        tracing
            .AddAspNetCoreInstrumentation()
            .AddHttpClientInstrumentation()
            .AddRedisInstrumentation();
    });

var app = builder.Build();
app.MapDefaultEndpoints();
app.MapEndpoints();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    await AppDbSeeder.SeedAsync(app.Services);
    
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();