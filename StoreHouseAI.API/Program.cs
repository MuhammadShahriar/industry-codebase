using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using StoreHouseAI.Core.DTOs;
using StoreHouseAI.Core.Interfaces;
using StoreHouseAI.Infrastructure;
using StoreHouseAI.Infrastructure.Data;
using StoreHouseAI.Service;
using StoreHouseAI.Service.Mappings;
using StoreHouseAI.Service.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddProfile<MappingProfiles>();
});


// Add configuration: connection string in appsettings.json
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// EF Core
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        "Server=DESKTOP-TA0HG5S;Database=StoreHouseAI;Trusted_Connection=True;TrustServerCertificate=True;",
        sql => sql.MigrationsAssembly("StoreHouseAI.Infrastructure")
    ));



// Add services to the container.

builder.Services.AddControllers();


// Repositories & UnitOfWork
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Application services
builder.Services.AddScoped<IProductService, ProductService>();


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
