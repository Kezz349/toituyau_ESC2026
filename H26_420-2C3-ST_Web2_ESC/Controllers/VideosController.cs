using H26_420_2C3_ST_Web2_ESC.Data;
using H26_420_2C3_ST_Web2_ESC.Models;
using Microsoft.AspNetCore.Components.Web;

namespace H26_420_2C3_ST_Web2_ESC.Controllers
{
    public class VideosController : Controller
    {
        public VideosController(WebApplication webApplication) : base(webApplication)
        {
        }

        protected override void AddRoutes()
        {
            webApp.MapGet("/home", () => HomeIndex());
            webApp.MapPost("/home", (HttpContext context) => HomeIndex(context));

            webApp.MapGet("/videos/{userId}", (int userId) => Index(userId));
            webApp.MapPost("/videos", (HttpContext context) => Index(context));

            webApp.MapGet("/videos/{userId}/{videoId}", (int userId, int videoId) => Details(userId, videoId));
            webApp.MapPost("/videos/edit", (HttpContext context) => Details(context));
        }

        public IResult HomeIndex()
        {
            var dictionary = new Dictionary<string, object>
            {
                {  "channelsVideos", DBContext.GetInstance().dbContextChannelsVideo.GetChannelsVideos() }
            };

            return ExecuteRazor<Views.Videos.VideosIndex>(dictionary).Result;
        }

        public IResult HomeIndex(HttpContext context)
        {
            IFormCollection form = context.Request.Form;

            int? id = context.Session.GetInt32("user_id");

            if (form.Keys.Contains("channels"))
            {
                return Results.Redirect($"/channels/{id}");
            }
            else if (form.Keys.Contains("videos"))
            {
                return Results.Redirect($"/videos/{id}");
            }
            else if (form.Keys.Contains("btn_admin_channels"))
            {
                return Results.Redirect("/admin/channels");
            }
            else if (form.Keys.Contains("btn_admin_videos"))
            {
                return Results.Redirect("/admin/videos");
            }
            else if (form.Keys.Contains("btn_admin_users"))
            {
                return Results.Redirect("/admin/users");
            }
            else
            {
                return Results.Redirect("/home");
            }
        }

        public IResult Index(int userId)
        {
            var dictionary = new Dictionary<string, object>
            {
                {  "user", DBContext.GetInstance().dbContextUsers.GetUser(userId) },
                {  "videos", DBContext.GetInstance().dbContextVideos.GetVideos(userId) }
            };

            return ExecuteRazor<Views.Videos.VideosIndexUser>(dictionary).Result;
        }

        public IResult Index(HttpContext context)
        {
            IFormCollection form = context.Request.Form;

            int videoId = Convert.ToInt32(form["video_id"]);
            int userId = Convert.ToInt32(form["user_id"]);

            if (context.Request.Form.ContainsKey("btn_add"))
            {
                return Results.Redirect($"/videos/{userId}/0");
            }
            else if (context.Request.Form.ContainsKey("btn_modify"))
            {
                return Results.Redirect($"/videos/{userId}/{videoId}");
            }
            else if (context.Request.Form.ContainsKey("btn_delete"))
            {
                Video video = DBContext.GetInstance().dbContextVideos.GetVideo(videoId);

                DBContext.GetInstance().dbContextVideos.Delete(video);

                if (File.Exists(Directory.GetCurrentDirectory() + $"/wwwroot/videos_uploads/User_{video.User.Id}/{video.FileName}"))
                {
                    File.Delete(Directory.GetCurrentDirectory() + $"/wwwroot/videos_uploads/User_{video.User.Id}/{video.FileName}");
                }

                return Results.Redirect($"/videos/{userId}");
            }
            else if (context.Request.Form.ContainsKey("btn_back"))
            {
                return Results.Redirect($"/home");
            }
            else
            {
                return Results.Redirect($"/videos/{userId}");
            }
        }

        public IResult Details(int userId, int videoId)
        {
            if (userId == 0)
            {
                return Results.Redirect("/home");
            }

            Video video = DBContext.GetInstance().dbContextVideos.GetVideo(videoId);

            if (videoId == 0 || video == null)
            {
                video = new Video();
                video.User = DBContext.GetInstance().dbContextUsers.GetUser(userId);
            }

            DateTime now = DateTime.Now;

            var dictionary = new Dictionary<string, object>
            {
                { "video", video },
                { "now", now }
            };

            return ExecuteRazor<Views.Videos.VideosDetails>(dictionary).Result;
        }

        public IResult Details(HttpContext context)
        {
            IFormCollection form = context.Request.Form;
            IFormFile videoFile = form.Files["video"];

            int userId = Convert.ToInt32(form["user_id"]);

            if (context.Request.Form.ContainsKey("btn_back"))
            {
                return Results.Redirect($"/videos/{userId}");
            }

            Video video = new Video();

            video.Id = Convert.ToInt32(form["video_id"]);
            video.Title = form["title"];
            video.CreationDate = DateTime.Parse(form["creation_date"]);
            video.User = DBContext.GetInstance().dbContextUsers.GetUser(userId);
            video.FileName = videoFile.FileName;

            if (context.Request.Form.ContainsKey("btn_add"))
            {
                if (videoFile != null && videoFile.Length > 0)
                {
                    string serverFilePath = $"{Directory.GetCurrentDirectory()}/wwwroot/videos_uploads/User_{userId}/{video.FileName}";

                    video.FilePath = $"/videos_uploads/User_{userId}/{video.FileName}";

                    MemoryStream memoryStreamVideo = new MemoryStream();

                    videoFile.CopyTo(memoryStreamVideo);

                    if (!Directory.Exists($"{Directory.GetCurrentDirectory()}/wwwroot/videos_uploads/User_{userId}/"))
                    {
                        Directory.CreateDirectory($"{Directory.GetCurrentDirectory()}/wwwroot/videos_uploads/User_{userId}/");
                    }

                    File.WriteAllBytes(serverFilePath, memoryStreamVideo.ToArray());

                    DBContext.GetInstance().dbContextVideos.Add(video);
                }
            }
            else if (context.Request.Form.ContainsKey("btn_modify"))
            {
                if (videoFile != null && videoFile.Length > 0)
                {
                    string serverFilePath = $"{Directory.GetCurrentDirectory()}/wwwroot/videos_uploads/User_{userId}/{video.FileName}";

                    video.FilePath = $"/videos_uploads/User_{userId}/{video.FileName}";

                    string oldFilePath = form["old_file_path"];

                    if (File.Exists(Directory.GetCurrentDirectory() + "/wwwroot" + oldFilePath))
                    {
                        File.Delete(Directory.GetCurrentDirectory() + "/wwwroot" + oldFilePath);
                    }

                    MemoryStream memoryStreamVideo = new MemoryStream();

                    videoFile.CopyTo(memoryStreamVideo);

                    File.WriteAllBytes(serverFilePath, memoryStreamVideo.ToArray());

                    DBContext.GetInstance().dbContextVideos.Modify(video);
                }
            }

            return Results.Redirect($"/videos/{userId}");
        }
    }
}
