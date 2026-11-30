using Microsoft.EntityFrameworkCore;
using Tracker.Data;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// .
var connectionString = builder.Configuration.GetConnectionString("Tracker")
    ?? throw new InvalidOperationException("connectionString required! (Tracker)");

builder.Services.AddDbContext<BooksDbContext>(options =>
    options.UseNpgsql(connectionString));

// .
builder.Services.AddIdentityApiEndpoints<IdentityUser>()
    .AddEntityFrameworkStores<BooksDbContext>();

// .

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "Tracker API");
    }); 
}

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.MapIdentityApi<IdentityUser>();

app.Run();

public partial class Program { }
