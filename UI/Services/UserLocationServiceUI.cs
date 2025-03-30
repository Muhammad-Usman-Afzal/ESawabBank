namespace UI.Services;

public class UserLocationServiceUI : BaseServiceUI<UserLocation>, IUserLocationRepoUI
{
    private readonly HttpClient _httpClient;
    private AppUsers _UserSession = new AppUsers();

    public UserLocationServiceUI(HttpClient httpClient, AppUsers userSession)
        : base(httpClient, userSession)
    {
        _httpClient = httpClient;
        _UserSession = userSession;

        _httpClient.DefaultRequestHeaders.Add("User-Agent", "YourAppName/1.0 (your@email.com)");

    }

    public async Task<Location> GetCurrentLocationAsync()
    {
        try
        {
            // Permission Check
            var status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
            if (status != PermissionStatus.Granted)
                return null;

            // Get Location
            var location = await Geolocation.GetLocationAsync(new GeolocationRequest
            {
                DesiredAccuracy = GeolocationAccuracy.High,
                Timeout = TimeSpan.FromSeconds(10)
            });

            return location;
        }
        catch (Exception ex)
        {
            UILogger.WriteLog($"Location Error: {ex.Message}");
            return new Location();
        }
    }

    public async Task<string?> GetCityFromCoordinates(double latitude, double longitude)
    {
        try
        {
            // Add language parameter for English
            string url = $"https://nominatim.openstreetmap.org/reverse?format=json&lat={latitude}&lon={longitude}&accept-language=en";
            var response = await _httpClient.GetStringAsync(url);

            using JsonDocument doc = JsonDocument.Parse(response);
            var address = doc.RootElement.GetProperty("address");

            string city = address.TryGetProperty("city", out var cityProp) ? cityProp.GetString() : "Unknown City";
            string country = address.GetProperty("country").GetString();

            return $"{city}, {country}";
        }
        catch (Exception ex)
        {
            UILogger.WriteLog($"Geocoding Error: {ex.Message}");
            return "Location Not Found";
        }
    }

}