using Application.Activities.Queries;
using Application.Core;
using Microsoft.CodeAnalysis.Options;
using Microsoft.EntityFrameworkCore;
using Persistence;

//var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

//Adding Services for DB Context
builder.Services.AddDbContext<Persistence.AppDBContextClass>(opt =>
{
    opt.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection"));
});
builder.Services.AddCors();
builder.Services.AddMediatR(x =>
x.RegisterServicesFromAssemblyContaining<GetActivitiesList.Handler>());

builder.Services.AddAutoMapper(cfg => { }, typeof(MappingProfiles));
var app = builder.Build();

//Adding cors
app.UseCors(x => x.AllowAnyHeader().AllowAnyMethod().WithOrigins("http://localhost:3000", "https://localhost:3000"));
// Configure the HTTP request pipeline.
app.MapControllers();

using var scope = app.Services.CreateScope();
var services = scope.ServiceProvider;

try
{
    var context = services.GetRequiredService<Persistence.AppDBContextClass>();
    await context.Database.MigrateAsync();
    await DBInitializer.SeedData(context);
}
catch (Exception ex)
{
    var logger = services.GetRequiredService<ILogger<Program>>();
    logger.LogError(ex, "An error occurred during migration.");
}
app.Run();
