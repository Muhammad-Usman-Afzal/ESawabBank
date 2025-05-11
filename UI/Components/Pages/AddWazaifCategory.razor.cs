using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MudBlazor;

namespace UI.Components.Pages
{
    public partial class AddWazaifCategory
    {
        [Inject]
        NavigationManager Navigation { get; set; }
        [Inject]
        public ISnackbar Snackbar { get; set; }


        AppUsers UserSession=new AppUsers();
        private bool _processing = false;

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            try
            {
                await base.OnAfterRenderAsync(firstRender);

                if (firstRender)
                {
                    string userJson = Preferences.Get("User", string.Empty);

                    if (!string.IsNullOrEmpty(userJson))
                    {
                        UserSession = JsonSerializer.Deserialize<AppUsers>(userJson) ?? new AppUsers();
                    }
                    if (UserSession == null || UserSession.Id == 0)
                    {
                        Navigation.NavigateTo("/signin");
                    }
                    else
                    {
                        await OnInitializedAsync();
                        StateHasChanged();
                    }
                }
            }
            catch (Exception ex) { UILogger.WriteLog(ex); }
        }

        protected override async Task OnInitializedAsync()
        {
            try
            {
                _processing = true;
                _ = InvokeAsync(StateHasChanged);

                if (UserSession != null)
                {

                }
                _processing = false;
            }
            catch (Exception ex)
            {
                UILogger.WriteLog(ex);
            }
            return;
        }

        private void NavigateToUpload()
        {
            Navigation.NavigateTo("/uploadSawabFile");

        }

    }
}
