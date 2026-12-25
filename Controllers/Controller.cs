using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components;

namespace H26_420_2C3_ST_Web2_ESC.Controllers
{
    public abstract class Controller
    {
        protected WebApplication webApp;

        public Controller(WebApplication wa)
        {
            webApp = wa;
            AddRoutes();
        }
        protected abstract void AddRoutes();

        protected async Task<IResult> ExecuteRazor<TComponent>(Dictionary<string, object?> dictionnaire) where TComponent : IComponent
        {
            //Étape pour créer le HtmlRenderer.
            IServiceCollection services = new ServiceCollection();
            services.AddLogging();
            //Accéder à la session dans le fichier razor
            services.AddHttpContextAccessor();
            services.AddSession();
            IServiceProvider serviceProvider = services.BuildServiceProvider();
            ILoggerFactory loggerFactory = serviceProvider.GetRequiredService<ILoggerFactory>();
            HtmlRenderer htmlRenderer = new HtmlRenderer(serviceProvider, loggerFactory);
            //Appeler pour convertir le .razor en html.
            string html = await htmlRenderer.Dispatcher.InvokeAsync(async () =>
            {
                var parametres = ParameterView.FromDictionary(dictionnaire);
                return (await htmlRenderer.RenderComponentAsync<TComponent>(parametres)).ToHtmlString();
            });
            //Retourner le résultat comme contenu de la route.
            return Results.Content(html, "text/html");
        }
    }
}
