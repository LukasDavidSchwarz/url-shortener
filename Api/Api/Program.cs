using Api.Links;
using Domain.Clicks;
using Domain.Links;
using FluentValidation;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddLogging();
builder.Services.AddOpenApi();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Database") 
                      ?? throw new NotImplementedException("No database connection string provided!")));

builder.Services.AddScoped<ILinkWriteRepository, LinkRepository>();
builder.Services.AddScoped<ILinkReadRepository, LinkRepository>();
builder.Services.AddScoped<IClickWriteRepository, ClickRepository>();
builder.Services.AddScoped<IClickReadRepository, ClickRepository>();
builder.Services.AddScoped<LinkFactory>();
builder.Services.AddScoped<LinkRedirector>();
builder.Services.AddScoped<LinkStatFactory>();
builder.Services.AddScoped<LinkDeactivator>();
builder.Services.AddScoped<IValidator<CreateLinkRequest>, CreateLinkRequestValidator>();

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

CreateLinkEndpoint.Map(app);
DeleteLinkEndpoint.Map(app);
GetLinkEndpoint.Map(app);
GetLinkStatsEndpoint.Map(app);
FollowLinkEndpoint.Map(app);

app.Run();

namespace Api
{
    public partial class Program { }
}
