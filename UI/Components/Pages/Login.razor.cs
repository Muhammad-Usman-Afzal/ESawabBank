using Microsoft.AspNetCore.Components.Web;
using MudBlazor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UI.Components.Pages
{
    public partial class Login
    {
        #region DI

        [Inject]
        public ISnackbar _snackbar { get; set; }
        [Inject]
        public NavigationManager _navigation { get; set; }
        [Inject]
        public IAppUsersRepoUI _appUsersRepoUI { get; set; }

        #endregion

        #region Variables

        private bool _processing = false;
        bool isShow;
        bool success;

        InputType PasswordInput = InputType.Password;
        string PasswordInputIcon = Icons.Material.Filled.VisibilityOff;
        string[] errors = { };
        int CountryCode = 92;
        string ContactNo = string.Empty;

        AppUsers Model = new AppUsers();
        MudTextField<string> pwField1;
        MudForm form;

        #endregion

        #region Functions

        private string PasswordMatch(string arg)
        {
            if (pwField1.Value != arg)
                return "Passwords don't match";
            return null;
        }

        void ButtonTestclick()
        {
            if (isShow)
            {
                isShow = false;
                PasswordInputIcon = Icons.Material.Filled.VisibilityOff;
                PasswordInput = InputType.Password;
            }
            else
            {
                isShow = true;
                PasswordInputIcon = Icons.Material.Filled.Visibility;
                PasswordInput = InputType.Text;
            }
        }

        async Task<AppUsers> ValidateLogin()
        {
            try
            {
                _processing = true;
                _ = InvokeAsync(StateHasChanged);
                await Task.Delay(1);

                Model.Contact = $"{CountryCode}{ContactNo}";

                if (Model == null || string.IsNullOrEmpty(Model.Contact) || string.IsNullOrEmpty(Model.Password))
                {
                    _snackbar.Add("Please provide Mobile Number & Password both", Severity.Error);
                    _processing = false;
                    return null;
                }
                else
                {
                    var result = await _appUsersRepoUI.ValidateLogin(Model);

                    if (result != null && !string.IsNullOrEmpty(result.BearerToken))
                    {
                        _navigation.NavigateTo("/home");
                        _processing = false;
                        return Model;
                    }
                    else
                    {
                        _snackbar.Add("Credentials doesn't match. Please try again", Severity.Error);
                        _processing = false;
                        StateHasChanged();
                        return null;
                    }
                }
            }
            catch (Exception ex)
            {
                UILogger.WriteLog(ex);
                _snackbar.Add(ex.Message, Severity.Error, (options) => { options.Icon = Icons.Material.Rounded.Error; });
                _processing = false;
                return null;
            }

        }

        public async void Enter(KeyboardEventArgs e)
        {
            if (e.Code == "Enter" || e.Code == "NumpadEnter")
            {
                await ValidateLogin();
            }
        }

        //back button
        private void back()
        {
            _navigation.NavigateTo("/");
        }
        //Sig nUp
        private void NavigateToSignUp()
        {
            _navigation.NavigateTo("/signup");
        }

        #endregion
    }
}
