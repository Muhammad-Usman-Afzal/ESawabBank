using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MudBlazor;

namespace UI.Components.Pages
{
    public partial class AddSawab
    {
        [Inject]
        public NavigationManager navigation { get; set; }
        [Inject]
        public ISnackbar Snackbar { get; set; }
        [Inject]
        public IEssaleSawabRepoUI _essaleSawabRepoUI { get; set; }

        AppUsers UserSession=new AppUsers();
        private bool _processing = false;

        List<EssaleSawab> EssaleSawabsList = new List<EssaleSawab>();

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
                    EssaleSawabsList = await _essaleSawabRepoUI.GetAll("EssaleSawab/GetEssaleSawab") ?? new List<EssaleSawab>();
                    EssaleSawabsList = EssaleSawabsList.Where(x => x.CreatedById == UserSession.Id).ToList();                }
                _processing = false;
            }
            catch (Exception ex)
            {
                UILogger.WriteLog(ex);
            }
            return;
        }

        private string FormatText(string text)
        {
            return text.Replace("(", " <br> (");
        }
    }
}
