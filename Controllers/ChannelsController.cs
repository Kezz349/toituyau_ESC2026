using H26_420_2C3_ST_Web2_ESC.Data;
using H26_420_2C3_ST_Web2_ESC.Models;

namespace H26_420_2C3_ST_Web2_ESC.Controllers
{
    public class ChannelsController : Controller
    {
        public ChannelsController(WebApplication webApplication) : base(webApplication)
        {
        }

        protected override void AddRoutes()
        {
            webApp.MapGet("/channels/{userId}", (int userId) => Index(userId));
            webApp.MapPost("/channels", (HttpContext context) => Index(context));
            
            webApp.MapGet("/channels/{userId}/{channelId}", (int userId, int channelId) => Details(userId, channelId));
            webApp.MapPost("/channels/edit", (HttpContext context) => Details(context));
        }

        public IResult Index(int userId)
        {
            var dictionary = new Dictionary<string, object>
            {
                {  "user", DBContext.GetInstance().dbContextUsers.GetUser(userId) },
                {  "channels", DBContext.GetInstance().dbContextChannels.GetChannelsForUser(userId) }
            };

            return ExecuteRazor<Views.Channels.ChannelsIndex>(dictionary).Result;
        }

        public IResult Index(HttpContext context)
        {
            IFormCollection form = context.Request.Form;

            int channelId = Convert.ToInt32(form["channel_id"]);
            int userId = Convert.ToInt32(form["user_id"]);

            if (context.Request.Form.ContainsKey("btn_add"))
            {
                return Results.Redirect($"/channels/{userId}/0");
            }
            else if (context.Request.Form.ContainsKey("btn_managing_video"))
            {
                return Results.Redirect($"/channels/manage/{userId}/{channelId}");
            }
            else if (context.Request.Form.ContainsKey("btn_modify"))
            {
                return Results.Redirect($"/channels/{userId}/{channelId}");
            }
            else if (context.Request.Form.ContainsKey("btn_delete"))
            {
                Channel channel = DBContext.GetInstance().dbContextChannels.GetChannel(channelId);

                DBContext.GetInstance().dbContextChannels.Delete(channel);

                return Results.Redirect($"/channels/{userId}");
            }
            else if (context.Request.Form.ContainsKey("btn_back"))
            {
                return Results.Redirect($"/home");
            }
            else
            {
                return Results.Redirect($"/channels/{userId}");
            }
        }

        public IResult Details(int userId, int channelId)
        {
            if (userId == 0)
            {
                return Results.Redirect("/home");
            }

            Channel channel = DBContext.GetInstance().dbContextChannels.GetChannel(channelId);

            if (channelId == 0 || channel == null)
            {
                channel = new Channel();
                channel.User = DBContext.GetInstance().dbContextUsers.GetUser(userId);
            }

            var dictionary = new Dictionary<string, object>
            {
                { "channel", channel }
            };

            return ExecuteRazor<Views.Channels.ChannelsDetails>(dictionary).Result;
        }

        public IResult Details(HttpContext context)
        {
            IFormCollection form = context.Request.Form;

            int userId = Convert.ToInt32(form["user_id"]);

            if (context.Request.Form.ContainsKey("btn_back"))
            {
                return Results.Redirect($"/channels/{userId}");
            }
            
            Channel channel = new Channel();

            channel.Id = Convert.ToInt32(form["channel_id"]);
            channel.Name = form["name"];
            channel.IsVisible = form["is_visible"] == "is_visible" ? true : false;
            channel.User = DBContext.GetInstance().dbContextUsers.GetUser(userId);

            if (context.Request.Form.ContainsKey("btn_add"))
            {
                DBContext.GetInstance().dbContextChannels.Add(channel);
            }
            else if (context.Request.Form.ContainsKey("btn_modify"))
            {
                DBContext.GetInstance().dbContextChannels.Modify(channel);
            }

            return Results.Redirect($"/channels/{userId}");
        }
    }
}
