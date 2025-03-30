namespace UI.Repositories;

public interface IUserLocationRepoUI : IBaseRepoUI<UserLocation>
{
    Task<Location> GetCurrentLocationAsync();
    Task<string> GetCityFromCoordinates(double latitude, double longitude);
}