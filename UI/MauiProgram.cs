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

            string APIBaseUrl = "https://amsapi.uit.edu/api/"; // UIT Public API
            //string APIBaseUrl = "http://192.168.43.128:8081/api/"; // Sharjeel Laptop IIS
            //string APIBaseUrl = "https://localhost:7241/api/"; // By Defual VS
            //string APIBaseUrl = "http://192.168.1.133:7241/api/"; //builder.Configuration.GetSection("APIBaseUrl").Value ?? "";

            // Add services to the container.
            builder.Services.AddMauiBlazorWebView();
            builder.Services.AddMudServices();
            builder.Services.AddBlazoredLocalStorage();
            builder.Services.AddAuthorizationCore();

            builder.Services.AddScoped<AuthenticationStateProvider, AuthStateProvider>();
            builder.Services.AddScoped<AppUsers>();

            builder.Services.AddScoped(typeof(IBaseRepoUI<>), typeof(BaseServiceUI<>));

            // Custom HttpClientHandler to ignore SSL validation
            var httpClientHandler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
            };

            builder.Services.AddHttpClient<IAppUsersRepoUI, AppUsersServiceUI>(client =>
            {
                client.BaseAddress = new Uri(APIBaseUrl);
            }).ConfigurePrimaryHttpMessageHandler(() => httpClientHandler);

            builder.Services.AddHttpClient<IDuaRepoUI, DuaServiceUI>(client =>
            {
                client.BaseAddress = new Uri(APIBaseUrl);
            }).ConfigurePrimaryHttpMessageHandler(() => httpClientHandler);

            builder.Services.AddHttpClient<IEsawabDetailsRepoUI, EsawabDetailsServiceUI>(client =>
            {
                client.BaseAddress = new Uri(APIBaseUrl);
            }).ConfigurePrimaryHttpMessageHandler(() => httpClientHandler);

            builder.Services.AddHttpClient<IEssaleSawabRepoUI, EssaleSawabServiceUI>(client =>
            {
                client.BaseAddress = new Uri(APIBaseUrl);
            }).ConfigurePrimaryHttpMessageHandler(() => httpClientHandler);

            builder.Services.AddHttpClient<ILawahikeenRepoUI, LawahikeenServiceUI>(client =>
            {
                client.BaseAddress = new Uri(APIBaseUrl);
            }).ConfigurePrimaryHttpMessageHandler(() => httpClientHandler);

            builder.Services.AddHttpClient<ISawabRequestRepoUI, SawabRequestServiceUI>(client =>
            {
                client.BaseAddress = new Uri(APIBaseUrl);
            }).ConfigurePrimaryHttpMessageHandler(() => httpClientHandler);

            builder.Services.AddHttpClient<IUserTaskRepoUI, UserTaskServiceUI>(client =>
            {
                client.BaseAddress = new Uri(APIBaseUrl);
            }).ConfigurePrimaryHttpMessageHandler(() => httpClientHandler);

            builder.Services.AddHttpClient<IEsawabCategoryRepoUI, EsawabCategoryServiceUI>(client =>
            {
                client.BaseAddress = new Uri(APIBaseUrl);
            }).ConfigurePrimaryHttpMessageHandler(() => httpClientHandler);

            builder.Services.AddHttpClient<IEsawabSubCategoryRepoUI, EsawabSubCategoryServiceUI>(client =>
            {
                client.BaseAddress = new Uri(APIBaseUrl);
            }).ConfigurePrimaryHttpMessageHandler(() => httpClientHandler);

            builder.Services.AddHttpClient<ICountriesRepoUI, CountriesServiceUI>(client =>
            {
                client.BaseAddress = new Uri(APIBaseUrl);
            }).ConfigurePrimaryHttpMessageHandler(() => httpClientHandler);

            builder.Services.AddHttpClient<ICitiesRepoUI, CitiesServiceUI>(client =>
            {
                client.BaseAddress = new Uri(APIBaseUrl);
            }).ConfigurePrimaryHttpMessageHandler(() => httpClientHandler);
            
            builder.Services.AddHttpClient<IUserLocationRepoUI, UserLocationServiceUI>(client =>
            {
                client.BaseAddress = new Uri(APIBaseUrl);
            }).ConfigurePrimaryHttpMessageHandler(() => httpClientHandler);

#if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
    		builder.Logging.AddDebug();
#endif

            

            return builder.Build();
        }
    }
}
