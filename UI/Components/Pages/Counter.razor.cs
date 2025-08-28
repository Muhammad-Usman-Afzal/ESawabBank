using MudBlazor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UI.Components.Pages
{
    public partial class Counter
    {
        [Inject]
        private NavigationManager Navigation { get; set; }
        [Inject]
        public MudBlazor.ISnackbar snackbar { get; set; }
        [Inject]
        private IDialogService DialogService { get; set; }

        AppUsers UserSession=new AppUsers();

        private MudMessageBox _mudMessageBox;
        private bool _processing = false;
        private int currentCount = 0;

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
                        Navigation.NavigateTo("/Tasbeeh");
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

        private void IncrementCount()
        {
            currentCount++;
        }

        public void SavaAndExitAsync()
        {
            snackbar.Add("Do you want to save", Severity.Success);
        }
        private readonly DialogOptions _closeOnEscape = new()
        {
            CloseOnEscapeKey = true,
            MaxWidth = MaxWidth.Large,
            FullWidth = true
        };

        private async Task OpenDialogAsync(DialogOptions options)
        {
            bool? result;
            result = await _mudMessageBox.ShowAsync(options);

            if (result == true)
            {

            }
            else
            {

            }
            StateHasChanged();
        }
    }
}
