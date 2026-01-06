/*No estaba en el codigo original se agrega porque asi esta en ejemplo*/
using DotnetPgDemo.Api.Models;
using Microsoft.EntityFrameworkCore;
/**/

DotNetEnv.Env.Load();

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// registring our AppDbContext in the DI container
// It is registered as a scoped lifetime
// string connectionString = builder.Configuration.GetConnectionString("Default") ?? throw new InvalidOperationException("Connection string with name 'Default' does not exists");
string connectionString = Environment.GetEnvironmentVariable("DB_CONNECTION") ?? throw new InvalidOperationException("Connection string with name 'Default' does not exists");
builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));

var app = builder.Build();

app.MapControllers();

app.Run();
