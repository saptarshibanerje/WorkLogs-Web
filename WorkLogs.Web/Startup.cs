using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using WorkLogs.Web.Services;
using WorkLogs.Web.Hubs;
using Newtonsoft.Json.Serialization;

namespace WorkLogs.Web
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        public void ConfigureServices(IServiceCollection services)
        {
            // Add MVC
            services.AddControllersWithViews(options => {
                options.Filters.Add<GlobalExceptionFilter>(); // Register globally
            });

            // Add Razor Pages
            services.AddRazorPages();

            // Add SignalR
            services.AddSignalR();

            // Add Session
            services.AddSession(options =>
            {
                options.IdleTimeout = System.TimeSpan.FromMinutes(30);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            // Add HttpClient and Services
            services.AddHttpClient<IApiClient, ApiClient>();
            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<IExportService, ExportService>();

            // Add AutoMapper
            services.AddAutoMapper(typeof(Startup));

            // Add Memory Cache
            services.AddMemoryCache();
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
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

            app.UseSession();

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");
                    
                endpoints.MapHub<WorkLogHub>("/worklogHub");
                
                endpoints.MapRazorPages();
            });
        }
    }
}
