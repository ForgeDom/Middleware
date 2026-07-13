using Middleware.Data;
using Middleware.Features.Users.Middleware;
using Middleware.Features.Users.Services;
using Microsoft.EntityFrameworkCore;

namespace Middleware
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddRazorPages(options =>
            {
                // Дозволяє шукати сторінки за межами /Pages (наприклад /Features/Users/Pages)
                options.RootDirectory = "/";
            });

            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            // Додавання кешу в оперативній пам'яті
            builder.Services.AddDistributedMemoryCache();

            // Підключення механізму сесій
            builder.Services.AddSession(options =>
            {
                // Час неактивності сесії до її завершення
                options.IdleTimeout = TimeSpan.FromHours(1);
                // Заборона доступу до cookie через JavaScript
                options.Cookie.HttpOnly = true;
                // Cookie є необхідним для роботи сайту (не потребує підтвердження)
                options.Cookie.IsEssential = true;
            });

            // Реєстрація сервісу користувачів у контейнері залежностей
            builder.Services.AddScoped<UserService>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Pages/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            // Увімкнення підтримки сесій
            app.UseSession();
            // Підключення власного Middleware авторизації
            app.UseAuth();

            app.UseAuthorization();

            app.MapRazorPages();

            app.Run();
        }
    }
}
