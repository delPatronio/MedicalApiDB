using Microsoft.EntityFrameworkCore;
using MedicalApi.Data;
using MedicalApi.Repositories;
using Microsoft.Extensions.Logging;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler =
            System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });
// Подключение PostgreSQL
builder.Services.AddDbContext<ClinicDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("Medical")
    )
    .LogTo(Console.WriteLine, LogLevel.Information)
);

// Подключение репозитория
// Репозиторий пациентов
builder.Services.AddScoped<IPatientRepository, PatientRepository>();
// Репозиторий выданных справок
builder.Services.AddScoped<ISpravkaRepository, SpravkaRepository>();
// Репозиторий видов справок
builder.Services.AddScoped<ISpravkaTypeRepository, SpravkaTypeRepository>();
// Репозиторий врачей
builder.Services.AddScoped<IAppointmentRepository, AppointmentRepository>();


// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "MedicalApi v1");
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
