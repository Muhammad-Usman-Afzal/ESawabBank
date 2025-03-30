using MudBlazor;

namespace UI.Components.Pages
{
    public partial class Signup
    {
        #region DI

        [Inject]
        public IAppUsersRepoUI _appUsersRepoUI { get; set; }
        [Inject]
        public ICountriesRepoUI _countriesRepoUI { get; set; }
        [Inject]
        public ICitiesRepoUI _citiesRepoUI { get; set; }
        [Inject]
        public IUserLocationRepoUI _userLocationRepoUI { get; set; }
        [Inject]
        public ISnackbar snackbar { get; set; }
        [Inject]
        public NavigationManager _navigation { get; set; }

        #endregion

        #region Variables

        bool _processing = false;
        bool IsCountrySelected = true;
        bool IsUserAlreadyExists = false;

        string contact = string.Empty;
        private string contactPattern = @"^\+?[0-9\s\-()]{7,13}$";  // Allows international formats (7-20 digits, optional + at start)
        string errorMsgContact= string.Empty;

        DateTime? DOB = DateTime.Now.AddYears(-35);

        AppUsers oModel = new AppUsers();
        Countries oCountry = new Countries();
        Cities oCity = new Cities();
        List<Countries> lstCountries = new List<Countries>();
        List<Cities> lstCities = new List<Cities>();

        #endregion

        #region Functions

        bool IsModelValidate()
        {
            return
            string.IsNullOrEmpty(oModel.FirstName) ||
            string.IsNullOrEmpty(oModel.Password) ||
            string.IsNullOrEmpty(oModel.Contact) || oModel.Contact.Length < 12 ||
            string.IsNullOrEmpty(oModel.Country) ||
            string.IsNullOrEmpty(oModel.City)
            ? false : true;
        }

        async void Save()
        {
            //var re=await _userLocationRepoUI.GetCurrentLocationAsync();

            //string ci= await _userLocationRepoUI.GetCityFromCoordinates(re.Latitude, re.Longitude);

            oModel.DOB = DOB;
            oModel.Contact = $"{oCountry.CountryCode}{contact}";

            if (IsModelValidate())
            {
                var res = await _appUsersRepoUI.Create("AppUsers/Create", oModel) ?? new AppUsers();

                if (res != null && res.Id > 0)
                {
                    snackbar.Add("You are successfully registered in App", Severity.Success);
                    await Task.Delay(1000);
                    _navigation.NavigateTo("login");
                }
                else
                {
                    snackbar.Add("An error occurred while creating account", Severity.Error);
                }
            }
            else
            {
                snackbar.Add("Please fill all required fields", Severity.Error);
            }
        }

        protected override async Task OnInitializedAsync()
        {
            try
            {
                _processing = true;
                _ = InvokeAsync(StateHasChanged);

                lstCountries = await _countriesRepoUI.GetAll("Countries/GetAllCountries") ?? new List<Countries>();

                lstCountries.RemoveAll(c => c.CountryName?.ToUpper().Contains("PAKISTAN") == false);

                _processing = false;
            }
            catch (Exception ex)
            {
                UILogger.WriteLog(ex);
            }
            return;
        }

        private async Task<IEnumerable<Countries>> SearchCountries(string value, CancellationToken token)
        {
            try
            {
                await Task.Delay(0);

                if (string.IsNullOrEmpty(value))
                    return lstCountries;
                return lstCountries.Where(x => x.CountryName != null ? x.CountryName.Contains(value, StringComparison.InvariantCultureIgnoreCase) : false);
            }
            catch (Exception ex)
            {
                snackbar.Add(ex.Message, Severity.Error);
                return new List<Countries>();
            }
        }

        async void WhenCountrySelect(Countries country)
        {
            try
            {
                if (country != null && country.Id > 0)
                {
                    oCountry = country;
                    oModel.Country = country.CountryName;

                    lstCities = await _citiesRepoUI.GetAll($"Cities/GetCitiesByCountry?CountryId={country.Id}") ?? new List<Cities>();

                    IsCountrySelected = false;
                    StateHasChanged();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private async Task<IEnumerable<Cities>> SearchCities(string value, CancellationToken token)
        {
            try
            {
                await Task.Delay(0);

                if (string.IsNullOrEmpty(value))
                    return lstCities;
                return lstCities.Where(x => x.CityName != null ? x.CityName.Contains(value, StringComparison.InvariantCultureIgnoreCase) : false).ToList();
            }
            catch (Exception ex)
            {
                snackbar.Add(ex.Message, Severity.Error);
                return new List<Cities>();
            }
        }

        void WhenCitySelect(Cities city)
        {
            try
            {
                if (city != null && city.Id > 0)
                {
                    oCity = city;
                    oModel.City = city.CityName;
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        void ClearCountriesAutoComplete()
        {
            oCountry = new Countries();
            oCity = new Cities();
            contact = string.Empty;
            oModel.Password = string.Empty;

            IsCountrySelected = true;
            StateHasChanged();
        }

        void ClearCitiesAutoComplete()
        {
            oCity = new Cities();
        }

        private async void ValidateContact()
        {
            if (!string.IsNullOrEmpty(contact))
            {
                oModel.Contact = $"{oCountry.CountryCode}{contact}"; 
            }

            if (string.IsNullOrEmpty(oModel.Contact))
            {
                errorMsgContact = "Please provide the Contact Number";
            }
            if (!string.IsNullOrEmpty(oModel.Contact))
            {
                IsUserAlreadyExists = await _appUsersRepoUI.GetBooleanByCondition($"AppUsers/IsUserAlreadyExists?UserProvidedContact={oModel.Contact}");
                errorMsgContact = "This contact already taken another user. Please try different one.";
            }
        }

        #endregion
    }
}
