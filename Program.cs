using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.OpenApi;
using Microsoft.AspNetCore.HttpLogging;
using System;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // ---------------------------
        // Configure Kestrel HTTP only
        // ---------------------------
        builder.WebHost.ConfigureKestrel(options =>
        {
            options.ListenLocalhost(5294);
        });

        // ---------------------------
        // 1️⃣ Add services
        // ---------------------------
        builder.Services.AddControllers();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "User Management API",
                Version = "v1"
            });
        });

        builder.Services.AddAuthentication();
        builder.Services.AddAuthorization();
        builder.Services.AddHttpLogging(logging =>
        {
            logging.LoggingFields = HttpLoggingFields.All;
        });

        var app = builder.Build();

        // ---------------------------
        // 2️⃣ Exception Handling & Swagger
        // ---------------------------
        if (app.Environment.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "User Management API V1");
                c.RoutePrefix = string.Empty;
            });
        }
        else
        {
            app.UseExceptionHandler("/error");
            app.UseHsts();
        }

        // ---------------------------
        // 3️⃣ Global Error-Handling Middleware
        // ---------------------------
        app.Use(async (context, next) =>
        {
            try
            {
                await next.Invoke();
            }
            catch (Exception ex)
            {
                app.Logger.LogError(ex, "Unhandled exception occurred.");
                context.Response.StatusCode = 500;
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsJsonAsync(new { error = "Internal server error." });
            }
        });

        // ---------------------------
        // 4️⃣ Token Validation Middleware
        // ---------------------------
        app.Use(async (context, next) =>
        {
            var token = context.Request.Headers["Authorization"].ToString();
            if (string.IsNullOrEmpty(token) || token != "MySecretToken")
            {
                context.Response.StatusCode = 401;
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsJsonAsync(new { error = "Unauthorized: Invalid or missing token." });
                app.Logger.LogWarning("Unauthorized request blocked: {Path}", context.Request.Path);
                return;
            }
            await next();
        });

        // ---------------------------
        // 5️⃣ HTTPS Enforcement Middleware (simulated)
        // ---------------------------
        app.Use(async (context, next) =>
        {
            var query = context.Request.Query;
            if (!query.ContainsKey("secure") || query["secure"] != "true")
            {
                context.Response.StatusCode = 400;
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsJsonAsync(new { error = "Simulated HTTPS Required" });
                app.Logger.LogWarning("Blocked non-HTTPS request: {Path}", context.Request.Path);
                return;
            }
            await next();
        });

        // ---------------------------
        // 6️⃣ Authentication Query Middleware
        // ---------------------------
        app.Use(async (context, next) =>
        {
            var query = context.Request.Query;
            if (!query.ContainsKey("authenticated") || query["authenticated"] != "true")
            {
                context.Response.StatusCode = 403;
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsJsonAsync(new { error = "Access Denied" });
                app.Logger.LogWarning("Unauthenticated access attempt: {Path}", context.Request.Path);
                return;
            }
            await next();
        });

        // ---------------------------
        // 7️⃣ Query Parameter Validation Middleware
        // ---------------------------
        app.Use(async (context, next) =>
        {
            foreach (var key in context.Request.Query.Keys)
            {
                var value = context.Request.Query[key];
                if (!IsSafeInput(value))
                {
                    context.Response.StatusCode = 400;
                    context.Response.ContentType = "application/json";
                    await context.Response.WriteAsJsonAsync(new { error = $"Invalid query parameter: {key}" });
                    app.Logger.LogWarning("Blocked unsafe input: {Key}={Value}", key, value);
                    return;
                }
            }
            await next();
        });

        // ---------------------------
        // 8️⃣ HTTP Logging
        // ---------------------------
        app.UseHttpLogging();

        // ---------------------------
        // 9️⃣ Custom Request Logging Middleware
        // ---------------------------
        app.Use(async (context, next) =>
        {
            Console.WriteLine($"➡️ Request Path: {context.Request.Path}");
            var start = DateTime.UtcNow;

            await next.Invoke();

            var duration = DateTime.UtcNow - start;
            Console.WriteLine($"⬅️ Response Status: {context.Response.StatusCode}");
            Console.WriteLine($"⏱️ Request Duration: {duration.TotalMilliseconds} ms");
        });

        // ---------------------------
        // 10️⃣ HTTPS Redirection & Auth
        // ---------------------------
        app.UseHttpsRedirection();
        app.UseAuthentication();
        app.UseAuthorization();

        // ---------------------------
        // 11️⃣ Map Controllers & Test Routes
        // ---------------------------
        app.MapControllers();

        app.MapGet("/", async context =>
        {
            await context.Response.WriteAsync("User Management API running asynchronously.");
        });

        // ---------------------------
        // 12️⃣ Input Validation Helper
        // ---------------------------
        bool IsSafeInput(string? input)
        {
            if (string.IsNullOrEmpty(input)) return true;
            // Allow letters, numbers, hyphens, underscores, dots, spaces, @ (for email)
            return Regex.IsMatch(input, @"^[a-zA-Z0-9\s\-_\.@]+$");
        }

        // ---------------------------
        // 13️⃣ Start Server
        // ---------------------------
        await app.RunAsync();
    }
}
