using Microsoft.Extensions.Logging;
using MudBlazor.Services;
using UI.Services;


namespace UI
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    
                });

            string APIBaseUrl = "https://localhost:7241/api/"; //builder.Configuration.GetSection("APIBaseUrl").Value ?? "";

            // Add services to the container.
            builder.Services.AddMauiBlazorWebView();
            builder.Services.AddMudServices();
            builder.Services.AddBlazoredLocalStorage();
            builder.Services.AddAuthorizationCore();

            builder.Services.AddScoped<AuthenticationStateProvider, AuthStateProvider>();

            builder.Services.AddScoped(typeof(IBaseRepoUI<>), typeof(BaseServiceUI<>));

            builder.Services.AddHttpClient<IAppUsersRepoUI, AppUsersServiceUI>(client =>
            {
                client.BaseAddress = new Uri(APIBaseUrl);
            });

#if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
    		builder.Logging.AddDebug();
#endif

            

            return builder.Build();
        }
    }
}
