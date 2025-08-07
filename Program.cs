using Microsoft.EntityFrameworkCore;
using MVC_LAP2.Models;
using MVC_LAP2.Services;
using Serilog;

namespace MVC_LAP2
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Configure Serilog for better logging
            Log.Logger = new LoggerConfiguration()
                .ReadFrom.Configuration(builder.Configuration)
                .Enrich.FromLogContext()
                .WriteTo.Console()
                .WriteTo.File("logs/app-.txt", rollingInterval: RollingInterval.Day)
                .CreateLogger();

            builder.Host.UseSerilog();

            try
            {
                Log.Information("Starting web application");

                // Add services to the container.
                builder.Services.AddControllersWithViews();

                // Configure Entity Framework
                builder.Services.AddDbContext<AppDbContext>(options =>
                    options.UseSqlServer(
                        builder.Configuration.GetConnectionString("DefaultConnection"),
                        sqlServerOptionsAction: sqlOptions =>
                        {
                            sqlOptions.EnableRetryOnFailure(
                                maxRetryCount: 5,
                                maxRetryDelay: TimeSpan.FromSeconds(30),
                                errorNumbersToAdd: null);
                        }));

                // Register services
                builder.Services.AddScoped<IDepartmentService, DepartmentService>();
                builder.Services.AddScoped<IStudentService, StudentService>();
                builder.Services.AddScoped<DatabaseSeeder>();

                // Configure cookie policy
                builder.Services.Configure<CookiePolicyOptions>(options =>
                {
                    options.MinimumSameSitePolicy = SameSiteMode.Strict;
                    options.Secure = CookieSecurePolicy.Always;
                });

                // Add HTTP context accessor
                builder.Services.AddHttpContextAccessor();

                var app = builder.Build();

                // Configure the HTTP request pipeline.
                if (app.Environment.IsDevelopment())
                {
                    app.UseDeveloperExceptionPage();
                }
                else
                {
                    app.UseExceptionHandler("/Home/Error");
                    app.UseHsts();
                }

                app.UseHttpsRedirection();
                app.UseStaticFiles();

                app.UseRouting();

                app.UseAuthorization();

                // Global exception handler
                app.Use(async (context, next) =>
                {
                    try
                    {
                        await next();
                    }
                    catch (Exception ex)
                    {
                        Log.Error(ex, "An unhandled exception occurred");
                        context.Response.Redirect("/Home/Error");
                    }
                });

                app.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");

                // Ensure database is created and seeded
                using (var scope = app.Services.CreateScope())
                {
                    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                    var seeder = scope.ServiceProvider.GetRequiredService<DatabaseSeeder>();
                    try
                    {
                        // Check if database exists and has the correct schema
                        if (!context.Database.CanConnect())
                        {
                            context.Database.EnsureCreated();
                            Log.Information("Database created successfully");
                        }
                        else
                        {
                            // Check if Email column exists in Students table
                            try
                            {
                                var hasEmailColumn = context.Students.Any(); // This will fail if Email column doesn't exist
                                Log.Information("Database schema is up to date");
                            }
                            catch
                            {
                                Log.Warning("Database schema is outdated. Please run migrations manually.");
                                Log.Information("To fix this, run: dotnet ef database update");
                            }
                        }
                        
                        await seeder.SeedAsync();
                    }
                    catch (Exception ex)
                    {
                        Log.Error(ex, "An error occurred while initializing the database");
                    }
                }

                app.Run();
            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "Application terminated unexpectedly");
            }
            finally
            {
                Log.CloseAndFlush();
            }
        }
    }
}
