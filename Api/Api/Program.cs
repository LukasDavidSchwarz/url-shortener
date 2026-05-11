using Domain;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Database") 
                      ?? throw new NotImplementedException("No database connection string provided!")));
builder.Services.AddScoped<ILinkRepository, LinkRepository>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        db.Database.Migrate();
    }
    
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.Run();

public partial class Program { }
