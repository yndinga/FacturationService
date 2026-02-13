using FacturationService.Application;
using FacturationService.Infrastructure;
using FacturationService.Api.Extensions;
using MediatR;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Layers
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// Health Checks
builder.Services.AddHealthChecks();

// Consul
builder.Services.AddConsulServices(builder.Configuration);

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new()
    {
        Title = "Facturation Service API",
        Version = "v1",
        Description = "Microservice de gestion de la facturation"
    });
});

var app = builder.Build();

// Appliquer automatiquement les migrations au démarrage
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<FacturationService.Infrastructure.Data.AppDbContext>();
        context.Database.Migrate();
        app.Logger.LogInformation("✅ Migrations facturation appliquées avec succès");
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "❌ Erreur lors de l'application des migrations facturation");
    }
}

// Swagger
app.UseSwagger();
app.UseSwaggerUI();

// Consul registration
app.UseConsulServiceDiscovery();

// Healthcheck endpoint
app.MapHealthChecks("/health");

// Endpoint racine
app.MapGet("/", () => Results.Ok(new
{
    message = "Le service de facturation fonctionne",
    version = "v1.0.0",
    status = "OK"
}))
.WithName("ServiceStatus")
.WithTags("Health");

// Groupe API v1
var api = app.MapGroup("/api/v1");

// Ici on ajoutera les endpoints de facturation (Factures, Lignes, Paiements, etc.)

await app.RunAsync();



