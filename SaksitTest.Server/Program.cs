using Microsoft.EntityFrameworkCore;
using SaksitTest.Server;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// TODO: Replace with your actual connection string from README.md
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? "<YOUR_CONNECTION_STRING_HERE>";
builder.Services.AddDbContext<ProjectDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseDefaultFiles();
app.MapStaticAssets();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.MapFallbackToFile("/index.html");

app.Run();
