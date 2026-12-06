using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using TravelPlaces11.Services;
using TravelPlaces11.Services.Contracts;
using TravelPLaces11.Data;

namespace TravelPlaces11.Web
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddDbContext<TravelPlaces11DbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.AddControllersWithViews(options =>
            {
                options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
            });
            builder.Services.AddAutoMapper(cfg => { }, typeof(Program));
            builder.Services.AddScoped<IPlaceService, PlaceService>();
            builder.Services.AddScoped<ILookupService, LookupService>();

            var app = builder.Build();

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error"); 
                app.UseHsts();
               
            }
            else
            {
                
                using var scope = app.Services.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<TravelPlaces11DbContext>();

                DemoData.Seed(db);
            }

            
            var culture = CultureInfo.InvariantCulture;
            app.UseRequestLocalization(new RequestLocalizationOptions
            {
                DefaultRequestCulture = new RequestCulture(culture),
                SupportedCultures = new List<CultureInfo> { culture },
                SupportedUICultures = new List<CultureInfo> { culture }
            });

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Place}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
