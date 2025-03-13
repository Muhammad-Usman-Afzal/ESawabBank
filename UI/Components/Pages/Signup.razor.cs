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
        public ISnackbar snackbar { get; set; }

        #endregion

        #region Variables

        bool _processing = false;
        bool IsCountrySelected = true;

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
            string.IsNullOrEmpty(oModel.Contact) ||
            string.IsNullOrEmpty(oModel.Country) ||
            string.IsNullOrEmpty(oModel.City)
            ? false : true;
        }

        async void Save()
        {
            oModel.DOB = DOB;

            if (IsModelValidate())
            {
                var res = await _appUsersRepoUI.Create("AppUsers/Create", oModel) ?? new AppUsers();

                if (res != null && res.Id > 0)
                {
                    snackbar.Add("You are successfully registered in App", Severity.Success);
                    oModel = new AppUsers();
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
            oCountry = null;
            oCity = null;

            IsCountrySelected = true;
            StateHasChanged();
        }

        void ClearCitiesAutoComplete()
        {
            oCity = null;
        }

        #endregion
    }
}
