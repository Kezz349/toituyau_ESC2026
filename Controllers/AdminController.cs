using H26_420_2C3_ST_Web2_ESC.Models;
using H26_420_2C3_ST_Web2_ESC.Data;

namespace H26_420_2C3_ST_Web2_ESC.Controllers
{
    public class AdminController : Controller
    {
        public AdminController(WebApplication webApplication) : base(webApplication)
        {
        }

        protected override void AddRoutes()
        {
            webApp.MapGet("/admin/users", () => IndexUsers());
            webApp.MapPost("/admin/users", (HttpContext context) => IndexUsers(context));

            webApp.MapGet("/admin/users/{userId}", (int userId) => DetailsUsers(userId));
            webApp.MapPost("/admin/users/edit", (HttpContext context) => DetailsUsers(context));


            webApp.MapGet("/admin/channels", () => IndexChannels());
            webApp.MapPost("/admin/channels", (HttpContext context) => IndexChannels(context));

            webApp.MapGet("/admin/videos", () => IndexVideos());
            webApp.MapPost("/admin/videos", (HttpContext context) => IndexVideos(context));
        }

        public IResult IndexUsers()
        {
            var dictionary = new Dictionary<string, object>
            {
                {  "users", DBContext.GetInstance().dbContextUsers.GetUsers() }
            };

            return ExecuteRazor<Views.Admin.AdminIndexUsers>(dictionary).Result;
        }

        public IResult IndexUsers(HttpContext context)
        {
            IFormCollection form = context.Request.Form;

            int userId = Convert.ToInt32(form["user_id"]);

            if (context.Request.Form.ContainsKey("btn_modify"))
            {
                return Results.Redirect($"/admin/users/{userId}");
            }
            else if (context.Request.Form.ContainsKey("btn_delete"))
            {
                User user = DBContext.GetInstance().dbContextUsers.GetUser(userId);
                List<Video> videos = DBContext.GetInstance().dbContextVideos.GetVideos(userId);

                DBContext.GetInstance().dbContextUsers.Delete(user);

                foreach (Video video in videos)
                {
                    if (File.Exists(Directory.GetCurrentDirectory() + "/wwwroot" + video.FilePath))
                    {
                        File.Delete(Directory.GetCurrentDirectory() + "/wwwroot" + video.FilePath);
                    }
                }

                return Results.Redirect($"/admin/users");
            }
            else if (context.Request.Form.ContainsKey("btn_back"))
            {
                return Results.Redirect($"/home");
            }
            else
            {
                return Results.Redirect($"/admin/users");
            }
        }

        public IResult DetailsUsers(int userId)
        {
            if (userId == 0)
            {
                return Results.Redirect("/home");
            }

            var dictionary = new Dictionary<string, object>
            {
                {  "user", DBContext.GetInstance().dbContextUsers.GetUser(userId) }
            };

            return ExecuteRazor<Views.Admin.AdminDetailsUsers>(dictionary).Result;
        }

        public IResult DetailsUsers(HttpContext context)
        {
            IFormCollection form = context.Request.Form;

            if (context.Request.Form.ContainsKey("btn_back"))
            {
                return Results.Redirect("/admin/users");
            }
            else if (context.Request.Form.ContainsKey("btn_modify"))
            {
                int userId = Convert.ToInt32(form["user_id"]);
                string firstName = form["first_name"];
                string lastName = form["last_name"];
                string email = form["email"];
                string password = form["password"];
                string role = form["role"];

                User user = new User();

                user.Id = userId;
                user.FirstName = firstName;
                user.LastName = lastName;
                user.Email = email;
                user.Password = password;
                user.Role = Enum.Parse<Role>(role);

                DBContext.GetInstance().dbContextUsers.Modify(user);

                return Results.Redirect("/admin/users");
            }
            else
            {
                return Results.Redirect("/admin/users");
            }
        }

        public IResult IndexChannels()
        {
            var dictionary = new Dictionary<string, object>
            {
                {  "channels", DBContext.GetInstance().dbContextChannels.GetChannelsForAdmin() }
            };

            return ExecuteRazor<Views.Admin.AdminIndexChannels>(dictionary).Result;
        }

        public IResult IndexChannels(HttpContext context)
        {
            IFormCollection form = context.Request.Form;

            int userId = Convert.ToInt32(form["user_id"]);
            int channelId = Convert.ToInt32(form["channel_id"]);

            if (context.Request.Form.ContainsKey("btn_back"))
            {
                return Results.Redirect($"/home");
            }
            if (context.Request.Form.ContainsKey("btn_back_admin"))
            {
                return Results.Redirect($"/admin/channels");
            }

            Channel channel = DBContext.GetInstance().dbContextChannels.GetChannel(channelId);

            if (context.Request.Form.ContainsKey("btn_delete"))
            {
                DBContext.GetInstance().dbContextChannels.Delete(channel);
                return Results.Redirect($"/admin/channels");
            }
            else if (context.Request.Form.ContainsKey("btn_manage_videos"))
            {
                return Results.Redirect($"/channels/manage/{userId}/{channelId}");
            }
            else
            {
                return Results.Redirect($"/admin/channels");
            }
        }

        public IResult IndexVideos()
        {
            var dictionary = new Dictionary<string, object>
            {
                {  "videos", DBContext.GetInstance().dbContextVideos.GetVideos() }
            };

            return ExecuteRazor<Views.Admin.AdminVideos>(dictionary).Result;
        }

        public IResult IndexVideos(HttpContext context)
        {
            IFormCollection form = context.Request.Form;

            int userId = Convert.ToInt32(form["user_id"]);
            int videoId = Convert.ToInt32(form["video_id"]);

            if (context.Request.Form.ContainsKey("btn_back"))
            {
                return Results.Redirect($"/home");
            }

            Video video = DBContext.GetInstance().dbContextVideos.GetVideo(videoId);

            if (context.Request.Form.ContainsKey("btn_delete"))
            {
                DBContext.GetInstance().dbContextVideos.Delete(video);
                return Results.Redirect($"/admin/videos");
            }
            else
            {
                return Results.Redirect($"/admin/videos");
            }
        }
    }
}
