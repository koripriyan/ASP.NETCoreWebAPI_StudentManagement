using Microsoft.EntityFrameworkCore;
using ASP.NET_Core_WebAPI.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddOpenApi();

// SQL Server database connection
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

//HTTPS Redirection
app.UseHttpsRedirection();

//Authorization
app.UseAuthorization();

//MapControllers
app.MapControllers();

app.Run();
