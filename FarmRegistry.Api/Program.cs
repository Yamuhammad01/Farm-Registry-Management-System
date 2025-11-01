using FarmRegistry.Core.Repository;
using FarmRegistry.Core.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);


// Register DbContext — use your actual connection string
builder.Services.AddDbContext<FarmRegistryDbContext>(options =>
  options.UseSqlServer("Server=DESKTOP-2PC1NCD;Database=Farm-Registry-Db; Trusted_Connection=True;TrustServerCertificate=True"));

// Register your service
builder.Services.AddScoped<FarmerService>();

builder.Services.AddControllers();
// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
