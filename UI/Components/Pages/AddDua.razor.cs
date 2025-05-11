using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MudBlazor;

namespace UI.Components.Pages
{
    public partial class AddDua
    {

        [Inject]
        public NavigationManager navigation { get; set; }
        [Inject]
        public ISnackbar Snackbar { get; set; }
        [Inject]
        public IDuaRepoUI _duaRepoUI { get; set; }



        private readonly DialogOptions _dialogOptions = new() { FullWidth = true, Position = DialogPosition.Center };

        AppUsers UserSession=new AppUsers();
        private bool _processing = false, viewDetails = false;




        Dua dua = new Dua();
        List<Dua> dualist = new List<Dua>();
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
                        navigation.NavigateTo("/signin");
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
                    dualist = await _duaRepoUI.GetAll($"Dua/GetDuaByUser?UserId={UserSession.Id}") ?? new List<Dua>();
                }
                _processing = false;
            }
            catch (Exception ex)
            {
                UILogger.WriteLog(ex);
            }
            return;
        }

        private void NavigateToAddform()
        {
            navigation.NavigateTo("/duareqform");
        }

        private void ShowDetails(Dua d)
        {
            dua = d;
            viewDetails = true;
        }


    }
}
