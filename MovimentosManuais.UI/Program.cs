using MovimentosManuais.BLL.Interfaces;
using MovimentosManuais.BLL.Services;
using MovimentosManuais.DAL.Data;
using MovimentosManuais.DAL.Interfaces;
using MovimentosManuais.DAL.Repositories;

namespace MovimentosManuais
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            // DI
            builder.Services.AddScoped<DbConnectionFactory>();
            builder.Services.AddScoped<IMovimentoRepository, MovimentoRepository>();
            builder.Services.AddScoped<IMovimentoManualService, MovimentoManualService>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
