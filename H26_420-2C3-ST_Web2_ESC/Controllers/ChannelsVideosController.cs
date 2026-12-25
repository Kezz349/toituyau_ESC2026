using H26_420_2C3_ST_Web2_ESC.Models;
using H26_420_2C3_ST_Web2_ESC.Data;
using System.ComponentModel;

namespace H26_420_2C3_ST_Web2_ESC.Controllers
{
    public class ChannelsVideosController : Controller
    {
        public ChannelsVideosController(WebApplication webApplication) : base(webApplication)
        {
        }

        protected override void AddRoutes()
        {
            webApp.MapGet("/channels/manage/{userId}/{channelId}", (int userId, int channelId) => Index(userId, channelId));
            webApp.MapPost("/channels/manage/", (HttpContext context) => Index(context));

            webApp.MapGet("/channels/manage/{userId}/{channelId}/{channelVideoId}", (int userId, int channelId, int channelVideoId) => Details(userId, channelId, channelVideoId));
            webApp.MapPost("/channels/manage/edit", (HttpContext context) => Details(context));
        }

        public IResult Index(int userId, int channelId)
        {
            var dictionary = new Dictionary<string, object>
            {
                {  "channelsVideos", DBContext.GetInstance().dbContextChannelsVideo.GetChannelsVideos(channelId) },
                {  "user", DBContext.GetInstance().dbContextUsers.GetUser(userId) },
                {  "channel", DBContext.GetInstance().dbContextChannels.GetChannel(channelId) }
            };

            return ExecuteRazor<Views.ChannelsVideos.ChannelsVideosIndex>(dictionary).Result;
        }

        public IResult Index(HttpContext context)
        {
            IFormCollection form = context.Request.Form;

            int channelId = Convert.ToInt32(form["channel_id"]);
            int userId = Convert.ToInt32(form["user_id"]);
            int channelVideoId = Convert.ToInt32(form["channel_video_id"]);

            ChannelVideo channelVideo = DBContext.GetInstance().dbContextChannelsVideo.GetChannelVideo(channelVideoId);

            if (context.Request.Form.ContainsKey("btn_add"))
            {
                return Results.Redirect($"/channels/manage/{userId}/{channelId}/0");
            }
            else if (context.Request.Form.ContainsKey("btn_modify"))
            {
                return Results.Redirect($"/channels/manage/{userId}/{channelId}/{channelVideo.Id}");
            }
            else if (context.Request.Form.ContainsKey("btn_delete"))
            {
                DBContext.GetInstance().dbContextChannelsVideo.Delete(channelVideo);

                return Results.Redirect($"/channels/manage/{userId}/{channelId}");
            }
            else if (context.Request.Form.ContainsKey("btn_back"))
            {
                return Results.Redirect($"/channels/{userId}");
            }
            else
            {
                return Results.Redirect($"/channels/manage/{userId}/{channelId}");
            }
        }

        public IResult Details(int userId, int channelId, int channelVideoId)
        {
            if (channelId == 0 || userId == 0)
            {
                return Results.Redirect("/home");
            }

            ChannelVideo channelVideo = DBContext.GetInstance().dbContextChannelsVideo.GetChannelVideo(channelVideoId);

            if (channelVideoId == 0 || channelVideo == null)
            {
                channelVideo = new ChannelVideo();
                channelVideo.Channel.Id = channelId;
            }

            Channel channel = DBContext.GetInstance().dbContextChannels.GetChannel(channelId);
            User user = DBContext.GetInstance().dbContextUsers.GetUser(userId);
            List <Video> videos = DBContext.GetInstance().dbContextVideos.GetVideos(userId);

            var dictionary = new Dictionary<string, object>
            {
                { "videos", videos },
                { "user", user },
                { "channel", channel },
                { "channelVideo", channelVideo }
            };

            return ExecuteRazor<Views.ChannelsVideos.ChannelsVideosDetails>(dictionary).Result;
        }

        public IResult Details(HttpContext context)
        {
            IFormCollection form = context.Request.Form;

            int userId = Convert.ToInt32(form["user_id"]);
            int channelId = Convert.ToInt32(form["channel_id"]);
            int channelVideoId = Convert.ToInt32(form["channel_video_id"]);
            int videoId = Convert.ToInt32(form["video_id"]);

            if (context.Request.Form.ContainsKey("btn_back"))
            {
                return Results.Redirect($"/channels/manage/{userId}/{channelId}");
            }

            ChannelVideo channelVideo = new ChannelVideo();

            channelVideo.Id = channelVideoId;
            channelVideo.Video = DBContext.GetInstance().dbContextVideos.GetVideo(videoId);
            channelVideo.Channel = DBContext.GetInstance().dbContextChannels.GetChannel(channelId);

            if (context.Request.Form.ContainsKey("btn_add"))
            {
                DBContext.GetInstance().dbContextChannelsVideo.Add(channelVideo);
            }
            else if (context.Request.Form.ContainsKey("btn_modify"))
            {
                DBContext.GetInstance().dbContextChannelsVideo.Modify(channelVideo);
            }

            return Results.Redirect($"/channels/manage/{userId}/{channelId}");
        }
    }
}
