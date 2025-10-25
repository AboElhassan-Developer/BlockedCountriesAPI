using BlockedCountriesAPI.BackgroundServices;
using BlockedCountriesAPI.Configuration;
using BlockedCountriesAPI.Middleware;
using BlockedCountriesAPI.Repositories;
using BlockedCountriesAPI.Repositories.Interfaces;
using BlockedCountriesAPI.Services;
using BlockedCountriesAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json.Serialization;

namespace BlockedCountriesAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
     
            // Add services to the container.
            builder.Services.AddControllers()
                .AddJsonOptions(options =>
                {
                    // Convert enums to strings instead of numbers
                    options.JsonSerializerOptions.Converters.Add(
                        new JsonStringEnumConverter());
                });


            //Custom validation error format
            builder.Services.Configure<ApiBehaviorOptions>(options =>
            {
                options.InvalidModelStateResponseFactory = context =>
                {
                    var errors = context.ModelState
                        .SelectMany(e => e.Value.Errors.Select(er => er.ErrorMessage))
                        .ToList();

                    return new BadRequestObjectResult(new
                    {
                        error = "Validation failed",
                        messages = errors
                    });
                };
            });


            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // Configuration
            builder.Services.Configure<GeolocationApiSettings>(
                builder.Configuration.GetSection("GeolocationApiSettings"));

           
            builder.Services.AddHttpClient();

            // Repositories (Singleton for thread-safe in-memory storage)
            builder.Services.AddSingleton<IBlockedCountryRepository, BlockedCountryRepository>();
            builder.Services.AddSingleton<IBlockedAttemptRepository, BlockedAttemptRepository>();

            // Services
            builder.Services.AddScoped<ICountryBlockService, CountryBlockService>();
            builder.Services.AddScoped<IGeolocationService, GeolocationService>();
            builder.Services.AddScoped<IBlockedAttemptLogger, BlockedAttemptLogger>();

            // Background Cleanup Service (runs every 5 minutes)
            builder.Services.AddHostedService<TemporalBlockCleanupService>();

            var app = builder.Build();

            // Global Exception Handling
            app.UseMiddleware<ExceptionHandlingMiddleware>();

            // Swagger (Development only)
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseAuthorization();
            app.MapControllers();

            app.Run();
        }
    }
}