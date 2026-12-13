using bankSystem.Aplication;
using bankSystem.Aplication.Interfaces;
using bankSystem.Aplication.mapping;
using bankSystem.InfraStructure.DBContext;
using bankSystem.InfraStructure.Presistence;
using bankSystem.InfraStructure.Repository;

using FluentValidation;
using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);
// Add services to the container.
builder.Services.AddSwaggerGen();

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddApplicationServices();
builder.Services.AddInfraStructureServices(builder.Configuration);
builder.Services.AddScoped<ICustomerRepository,CustomerRepository>();
builder.Services.AddDbContext<Context>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddAutoMapper(
    typeof(MappingProfile)
);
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
