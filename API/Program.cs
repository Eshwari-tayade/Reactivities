using Application.Activities.Command;
using Application.Activities.Queries;
using Application.Core;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Application.Activities.Validators;
using Persistence;
using API.Middleware;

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
{
    x.RegisterServicesFromAssemblyContaining<GetActivitiesList.Handler>();
    x.AddOpenBehavior(typeof(ValidationBehaviour<,>));
}
);

builder.Services.AddAutoMapper(cfg => { }, typeof(MappingProfiles));
builder.Services.AddValidatorsFromAssemblyContaining<CreateActivityValidators>();
builder.Services.AddTransient<ExceptionMiddleware>();// Transient service means it will get initialized when its needed and will be destroyed after the request is completed. It is used for lightweight, stateless services that do not maintain any state between requests.


var app = builder.Build();

app.UseMiddleware<ExceptionMiddleware>();//Adding the middleware to the pipeline and it needs to be added before the app.MapControllers() so that it can catch any exceptions thrown by the controllers.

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
