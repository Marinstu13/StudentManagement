using StudentManagement.BL;
using StudentManagement.DL;
using StudentManagement.Host.Healthchecks;
using StudentManagement.Host.Validators;
using FluentValidation;
using Mapster;
using Microsoft.OpenApi.Models;
using Serilog;
using Serilog.Sinks.SystemConsole.Themes;

namespace StudentManagement.Host
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Serilog configuration (Logging)
            Log.Logger = new LoggerConfiguration()
                .ReadFrom.Configuration(builder.Configuration)
                .Enrich.FromLogContext()
                .WriteTo.Console(theme: AnsiConsoleTheme.Code)
                .CreateLogger();

            // Register application layers
            builder.Services
                .AddDataLayer(builder.Configuration) // From DL Project
                .AddBusinessLayer();                // From BL Project

            // Setup Mapster mapping
            builder.Services.AddMapster();

            // Setup FluentValidation
            builder.Services
                .AddValidatorsFromAssemblyContaining<AddStudentRequestValidator>();

            builder.Services.AddControllers();

            // OpenAPI and Swagger documentation setup
            builder.Services.AddOpenApi();
            builder.Services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo { Title = "Student Management API", Version = "v1" });
            });

            builder.Host.UseSerilog();

            // Register Health Checks
            builder.Services
                .AddHealthChecks()
                .AddCheck<MyCustomHealtcheck>("student_db_check");

            var app = builder.Build();

            // Configure the HTTP request pipeline
            app.MapHealthChecks("/healthz");

            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            // Swagger UI configuration
            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint("v1/swagger.json", "StudentManagement V1");
            });

            app.UseSwagger();

            // app.UseHttpsRedirection(); // Uncomment if using HTTPS

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}