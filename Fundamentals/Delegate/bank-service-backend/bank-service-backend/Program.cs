
using banck_services.Application;
using banck_services.Application.Dtos;
using banck_services.Application.Interfaces;
using banck_services.Application.Mapping;
using bank_service.Infrastructure;
using bank_service.Infrastructure.Presistence;
using bank_service.Infrastructure.Repository;
using bank_service.Infrastructure.Services;
using Mapster;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler =
            System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddApplicationServices();
builder.Services.AddInfraStructureServices(builder.Configuration);
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddMapster();
builder.Services.AddHostedService<GenerateStatmentsService>();
builder.Services.Configure<EmailSettings>(
builder.Configuration.GetSection("EmailSettings"));


builder.Services.AddTransient<IEmailService, EmailService>();
MapsterConfig.RegisterMappings();
builder.Services.AddDbContext<Context>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
