using DependencyInjection_01.Models;

namespace DependencyInjection_01
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddMvc();

            builder.Services.AddSingleton<IStudentRepository, MockStudentRepository>();

            var app = builder.Build();

            app.UseRouting();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Student}/{action=Index}/{id?}"
            );

            app.Run();

        }
    }
}
