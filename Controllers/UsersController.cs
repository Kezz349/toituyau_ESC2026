using H26_420_2C3_ST_Web2_ESC.Data;
using H26_420_2C3_ST_Web2_ESC.Models;

namespace H26_420_2C3_ST_Web2_ESC.Controllers
{
    public class UsersController : Controller
    {
        public UsersController(WebApplication webApplication) : base(webApplication)
        {
        }


        protected override void AddRoutes()
        {
            webApp.MapPost("/connect", (HttpContext context) => Connect(context));
            webApp.MapPost("/disconnect", (HttpContext context) => Disconnect(context));

            webApp.MapGet("/register", () => Register());
            webApp.MapPost("/register", (HttpContext context) => Register(context));

        }

        public IResult Connect(HttpContext context)
        {
            IFormCollection form = context.Request.Form;

            if (form.Keys.Contains("btn_connect"))
            {
                string firstName = form["first_name"];
                string password = form["password"];

                User? user = DBContext.GetInstance().dbContextUsers.VerifyConnection(firstName, password);

                if (user != null)
                {
                    context.Session.SetInt32("user_id", user.Id);
                    context.Session.SetInt32("active", 1);
                    context.Session.SetString("first_name", user.FirstName);
                    context.Session.SetString("email", user.Email);
                    context.Session.SetString("role", user.Role.ToString());
                }
                else
                {
                    context.Session.Remove("user_id");
                    context.Session.Remove("active");
                    context.Session.Remove("first_name");
                    context.Session.Remove("email");
                    context.Session.Remove("role");
                }
            }
            return Results.Redirect(context.Request.Headers["Referer"]);
        }

        public IResult Disconnect(HttpContext context)
        {

            IFormCollection form = context.Request.Form;

            if (form.Keys.Contains("btn_disconnect"))
            {
                context.Session.Remove("user_id");
                context.Session.Remove("active");
                context.Session.Remove("first_name");
                context.Session.Remove("email");
                context.Session.Remove("role");
            }

            return Results.Redirect("/");
        }

        public IResult Register()
        {
            var dictionary = new Dictionary<string, object> { };

            return ExecuteRazor<Views.Login.LoginForm>(dictionary).Result;
        }

        public IResult Register(HttpContext context)
        {
            IFormCollection form = context.Request.Form;

            if (form.Keys.Contains("btn_back"))
            {
                return Results.Redirect("/");
            }
            else if (form.Keys.Contains("btn_register"))
            {
                string firstName = form["first_name"];
                string lastName = form["last_name"];
                string email = form["email"];
                string password = form["password"];
                string role = form["role"];

                User user = new User();

                user.FirstName = firstName;
                user.LastName = lastName;
                user.Email = email;
                user.Password = password;
                user.Role = Enum.Parse<Role>(role);

                DBContext.GetInstance().dbContextUsers.Add(user);

                return Results.Redirect("/home");
            }
            else
            {
                return Results.Redirect("/home");
            }

        }
    }
}
