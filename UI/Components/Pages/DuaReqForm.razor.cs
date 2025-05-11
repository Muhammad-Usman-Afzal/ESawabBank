using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using MudBlazor;

namespace UI.Components.Pages
{
    public partial class DuaReqForm
    {
        [Inject]
        public NavigationManager navigation { get; set; }
        [Inject]
        public ISnackbar Snackbar { get; set; }
        [Inject]
        public IDuaRepoUI _duaRepoUI { get; set; }

        AppUsers UserSession=new AppUsers();
        private bool _processing = false;
        Dua Model = new Dua();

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

        private async void Save()
        {
            if (Validate())
            {
                Model.CreatedById = UserSession.Id;

                var result = await _duaRepoUI.Create("Dua/Create", Model)??new Dua();

                if (result.Id > 0)
                {
                    Snackbar.Add("Your Dua Request Has been Successfully Submited May Allah fullfill Your All Wishes", Severity.Success);
                    navigation.NavigateTo("/dua");
                }

            }
        }

        private bool Validate()
        {
            if (UserSession != null)
            {
                if (!string.IsNullOrEmpty(Model.DuaFor) && !string.IsNullOrEmpty(Model.DuaSubject) && !string.IsNullOrEmpty(Model.DuaDetails))
                {
                    return true;
                }
                else
                {
                    Snackbar.Add("Fill all the Required Data", Severity.Error);
                    return false;
                }

            }
            else
            {
                Snackbar.Add("Your Session has been closed kindly again login Thank You", Severity.Info);
                Task.Delay(2000);
                navigation.NavigateTo("/signin");
                return false;
            }

        }
    }
}
