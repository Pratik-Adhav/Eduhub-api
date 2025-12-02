using System.Net;
using Microsoft.ApplicationInsights.Extensibility;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using OnlineCourse.API.Middlewares;
using OnlineCourse.Data;
using OnlineCourse.Service;
using Serilog;
using Serilog.Templates;

namespace OnlineCourse.API;

public class Program
{
    public static void Main(string[] args)
    {// Configure Serilog with the settings
        Log.Logger = new LoggerConfiguration()
            .WriteTo.Console()
            .WriteTo.Debug()
            .MinimumLevel.Information()
            .Enrich.FromLogContext()
            .CreateBootstrapLogger();

        try
        {

            //We have 2 parts here, one is service configuration for DI and 2nd one is Middlewares

            #region Service Configuration
            
            var builder = WebApplication.CreateBuilder(args);

            var configuration = builder.Configuration;
            
            builder.Services.AddApplicationInsightsTelemetry();

            builder.Host.UseSerilog((context, services, loggerConfiguration) => loggerConfiguration
                .ReadFrom.Configuration(context.Configuration)
                .ReadFrom.Services(services)
                .WriteTo.Console(new ExpressionTemplate(
                    // Include trace and span ids when present.
                    "[{@t:HH:mm:ss} {@l:u3}{#if @tr is not null} ({substring(@tr,0,4)}:{substring(@sp,0,4)}){#end}] {@m}\n{@x}"))
                .WriteTo.ApplicationInsights(
                    services.GetRequiredService<TelemetryConfiguration>(),
                    TelemetryConverter.Traces));

            Log.Information("Starting the Eduhub API...");
            
            //DB configuration goes here
            builder.Services.AddDbContextPool<OnlineCourseDBContext>(options =>
            {
                options.UseSqlServer(
                    configuration.GetConnectionString("DbContext"),
                    providerOptions => providerOptions.EnableRetryOnFailure());
                //This is used for just testing purpose and only on dev env. Do not use this in PROD env
                //options.EnableSensitiveDataLogging();
            });
            
            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();
            
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            
            //service DI
            builder.Services.AddScoped<ICourseCategoryRepository, CourseCategoryRepository>();
            builder.Services.AddScoped<ICourseCategoryService, CourseCategoryService>();
            builder.Services.AddScoped<ICourseRepository, CourseRepository>();
            builder.Services.AddScoped<ICourseService, CourseService>();
            
            // Register IMiddleware implementations only
            builder.Services.AddTransient<RequestBodyLoggingMiddleware>();
            builder.Services.AddTransient<ResponseBodyLoggingMiddleware>();
            
            // Retrieve allowed origins from configuration
            var allowedOrigins = builder.Configuration.GetValue<string>("AllowedOrigins")?.Split(';');
            const string MyAllowSpecificOrigins = "_myAllowSpecificOrigins"; // Define a policy name

            builder.Services.AddCors(options =>
            {
                options.AddPolicy(MyAllowSpecificOrigins,
                    builder =>
                    {
                        if (allowedOrigins != null)
                        {
                            builder.WithOrigins(allowedOrigins)
                                .AllowAnyHeader()
                                .AllowAnyMethod();
                        }
                    });
            });
            #endregion
            
            #region Middlewares
            
            var app = builder.Build();

            
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                //app.MapOpenApi();
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseCors(MyAllowSpecificOrigins);
            
            app.UseExceptionHandler(errorApp =>
            {
                errorApp.Run(async context =>
                {
                    var exceptionHandlerPathFeature = context.Features.Get<IExceptionHandlerPathFeature>();
                    var exception = exceptionHandlerPathFeature?.Error;

                    Log.Error(exception, "Unhandled exception occurred. {ExceptionDetails}", exception?.ToString());
                    Console.WriteLine(exception?.ToString());
                    context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                    await context.Response.WriteAsync("An unexpected error occurred. Please try again later.");
                });
            });

            app.UseMiddleware<RequestResponseLoggingMiddleware>();
            app.UseMiddleware<RequestBodyLoggingMiddleware>();
            app.UseMiddleware<ResponseBodyLoggingMiddleware>();
            
            app.UseAuthorization();


            app.MapControllers();

            app.Run();
            
            #endregion
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "Host terminated unexpectedly");
        }
        finally
        {
            Log.CloseAndFlush();
        }
        
    }
}