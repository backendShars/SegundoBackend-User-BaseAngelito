using Microsoft.EntityFrameworkCore;
using WebApplication1.Profile.Application.Internal.CommandServices;
using WebApplication1.Profile.Application.Internal.QueryServices;
using WebApplication1.Profile.Domain.Repositories;
using WebApplication1.Profile.Domain.Services;
using WebApplication1.Profile.Infrastructure.Persistence.EFC.Repositories;
using WebApplication1.Shared.Domain.Repositories;
using WebApplication1.Shared.Infrastructure.Persistence.EFC.Configuration;
using WebApplication1.Shared.Infrastructure.Persistence.EFC.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Database Connections
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
{
    if (connectionString != null) options.UseMySQL(connectionString);
}); 

// Dependency Injection
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserCommandService, UserCommandService>();
builder.Services.AddScoped<IUserQueryService, UserQueryService>(); 

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<AppDbContext>();
    context.Database.EnsureCreated();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();