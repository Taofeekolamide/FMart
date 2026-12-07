using FMart.Application;
using FMart.Infrastructure;
using FMart.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

// Register application services
builder.Services.AddApplication();

// Database configuration
builder.Services.AddInfrastructure(builder.Configuration);

// Add services to the container.
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapGet("/api/health/database",
    async (DatabaseConnectionChecker checker, CancellationToken cancellationToken) =>
    {
        var connected = await checker.CanConnectAsync(cancellationToken);

        return connected
            ? Results.Ok(new { status = "Connected" })
            : Results.Problem("Database connection failed.");
    });

app.UseHttpsRedirection();

app.Run();