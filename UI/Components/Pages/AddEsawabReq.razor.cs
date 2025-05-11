using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MudBlazor;

namespace UI.Components.Pages
{
    public partial class AddEsawabReq
    {
        [Inject]
        public NavigationManager navigation { get; set; }
        [Inject]
        public ISnackbar Snackbar { get; set; }
        [Inject]
        public ISawabRequestRepoUI _sawabRequestRepoUI { get; set; }


        AppUsers UserSession=new AppUsers();
        private DateTime? _date = DateTime.Today.AddDays(1);
        private bool _processing = false;


        SawabRequest Model = new SawabRequest();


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

        //protected override async Task OnInitializedAsync()
        //{
        //    try
        //    {
        //        _processing = true;
        //        _ = InvokeAsync(StateHasChanged);

        //        if (UserSession != null)
        //        {
        //        }
        //        _processing = false;
        //    }
        //    catch (Exception ex)
        //    {
        //        UILogger.WriteLog(ex);
        //    }
        //    return;
        //}

        private async void Save()
        {
            Model.EventDate = (DateTime)_date;
            if (Validate())
            {
                Model.CreatedById = UserSession.Id;

                var result = await _sawabRequestRepoUI.Create("SawabRequest/Create", Model)??new SawabRequest();

                if (result.Id > 0)
                {
                    Snackbar.Add("Your Essal e Sawab Request Has been Successfully Submited Kindly Wait our teem will contact with you", Severity.Success);
                    navigation.NavigateTo("/Esawabreq");
                }

            }
        }

        private bool Validate()
        {
            if (UserSession != null)
            {
                if (!string.IsNullOrEmpty(Model.RequestPourpose) && !string.IsNullOrEmpty(Model.BeneficiaryName) && !string.IsNullOrEmpty(Model.Relation)
                    && !string.IsNullOrEmpty(Model.Details))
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
