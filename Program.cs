using Microsoft.EntityFrameworkCore;
using FaturaApp.Api.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// PostgreSQL ve EF Core Bağlantısını Konfigüre Ediyoruz
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();

// Swagger/OpenAPI Desteği (API dokümantasyonu testleri için faydalı olacaktır)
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
