using H26_420_2C3_ST_Web2_ESC.Models;
using H26_420_2C3_ST_Web2_ESC.Data;
using H26_420_2C3_ST_Web2_ESC.Controllers;
namespace H26_420_2C3_ST_Web2_ESC
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // Kevin Pariseau

            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddDistributedMemoryCache();

            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });
            builder.Services.AddHttpContextAccessor();
            
            var app = builder.Build();

            app.UseStaticFiles();
            app.UseSession();

            app.MapGet("/", () => Results.Redirect("/home"));

            string connectionString = builder.Configuration.GetConnectionString("Database")!;
            DBContext.Initialiser(connectionString);

            UsersController usersController = new UsersController(app);
            VideosController videosController = new VideosController(app);
            ChannelsController channelsCntroller = new ChannelsController(app);
            ChannelsVideosController channelsVideosController = new ChannelsVideosController(app);
            AdminController adminController = new AdminController(app);

            app.Run();
        }
    }
}
