using MudBlazor;

namespace UI.Components.Pages
{
    public partial class Signup
    {
        [Inject]
        public IAppUsersRepoUI _appUsersRepoUI { get; set; }
        [Inject]
        public ISnackbar snackbar { get; set; }

        AppUsers oModel=new AppUsers();

        async void Save()
        {
            var res = await _appUsersRepoUI.Create("AppUsers/Create", oModel) ?? new AppUsers();

            if (res != null && res.Id > 0)
            {
                snackbar.Add("User has been saved successfully", Severity.Success);
                oModel = new AppUsers();
                //navigation.NavigateTo("/createuser", forceLoad: true);
            }
            else
            {
                snackbar.Add("An error occurred while adding Infrastructure", Severity.Error);
            }
        }
    }
}
