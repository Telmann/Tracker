using Microsoft.EntityFrameworkCore;
using Tracker.Data;
using Microsoft.AspNetCore.Identity;
using Tracker.Repositories;
using Tracker.Services;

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
builder.Services.AddScoped<BookNotesRepository>();
builder.Services.AddScoped<BookNotesService>();

builder.Services.AddScoped<BookRepository>();
builder.Services.AddScoped<BookService>();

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
