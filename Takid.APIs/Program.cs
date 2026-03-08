using Microsoft.AspNetCore.Identity;
using Takid.APIs.Middlewares;
using Takid.APIs.Extensions;
using Takid.Core.Entities.Identity;
using Takid.Repository.Data;
using Takid.Repository.Data.DataSeed;
using Takid.Repository.Identity;
using Takid.Repository.Identity.DataSeed;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder
    .AddApplicationServices()
    .AddIdentityServices()
    .AddSwaggerServices();

var app = builder.Build();

// Seed Databases
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    // Seed Main DB
    var takidDb = services.GetRequiredService<TakidDbContext>();
    await TakidDbContextSeed.SeedAsync(takidDb);

    // Seed Identity DB
    var identityDb = services.GetRequiredService<AppIdentityDbContext>();
    await identityDb.Database.MigrateAsync();

    var userManager = services.GetRequiredService<UserManager<AppUser>>();
    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
    await AppIdentityDbContextSeed.SeedUsersAsync(userManager, roleManager);
}

// Middleware Pipeline
app.UseMiddleware<ExceptionMiddleware>();

app.UseSwagger();
app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Takid API v1"));

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
