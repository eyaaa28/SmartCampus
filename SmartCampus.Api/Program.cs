using SmartCampus.Api.Extensions;
using SmartCampus.Infrastructure.Persistence;
using SmartCampus.Infrastructure.Extensions;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddInfrastructure(
    builder.Configuration["MongoDb:ConnectionString"]!,
    builder.Configuration["MongoDb:DatabaseName"]!);
builder.Services.AddAuthServices(builder.Configuration);
builder.Services.AddApplicationServices();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

await app.Services.GetRequiredService<MongoDbContext>().EnsureIndexesAsync();

await app.SeedAdminAsync();

app.UseExceptionHandler();
app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
