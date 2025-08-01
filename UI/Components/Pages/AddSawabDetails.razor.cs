using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.JSInterop;
using MudBlazor;

namespace UI.Components.Pages
{
    public partial class AddSawabDetails
    {
        [Inject]
        public IDialogService Dialog { get; set; }
        [Inject]
        public NavigationManager navigation { get; set; }
        [Inject]
        public ISnackbar Snackbar { get; set; }
        [Inject]
        public IJSRuntime _jSRuntime { get; set; }
        [Inject]
        public ILocalStorageService _localStorage { get; set; }
        [Inject]
        public IEssaleSawabRepoUI _essaleSawabRepoUI { get; set; }
        [Inject]
        public IEsawabDetailsRepoUI _esawabDetailsRepoUI { get; set; }

        AppUsers UserSession=new AppUsers();
        EsawabDetails sawabDetails = new EsawabDetails();
        EssaleSawab eSawab = new EssaleSawab();
        List<EssaleSawab> eSawabList = new List<EssaleSawab>();
        List<EssaleSawab> eSawabCatGroupList = new List<EssaleSawab>();
        List<EssaleSawab> eSawabCountList = new List<EssaleSawab>();
        List<EsawabDetails> sawabDetailsList = new List<EsawabDetails>();


        [Parameter]
        public int SubCat { get; set; }
        int SawabCount;
        private bool _processing = false;
        private string searchES = "";
        private EssaleSawab selectedSE = null;
        private bool _visible;
        private readonly DialogOptions _backdropClick = new() { BackdropClick = false, Position = DialogPosition.Center };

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
                    eSawabList = await _essaleSawabRepoUI.GetAll("EssaleSawab/GetEssaleSawab") ?? new List<EssaleSawab>();
                    eSawabList = eSawabList.Where(x => x.Esawab.CreatedById == UserSession.Id).ToList();
					sawabDetailsList = await _esawabDetailsRepoUI.GetAll($"EsawabDetails/GetEsawabDetailsBySubCategory?SubCatId={SubCat}") ?? new List<EsawabDetails>();
					sawabDetailsList = sawabDetailsList.Where(x => x.CreatedById == UserSession.Id).ToList();
					eSawabCatGroupList = eSawabList.GroupBy(x => x.Esawab.CatId).Select(a => a.FirstOrDefault()).ToList();
                    //eSawabCountList = eSawabList.GroupBy(x => x.EsawabId).
                }
                _processing = false;
            }
            catch (Exception ex)
            {
                UILogger.WriteLog(ex);
            }
            return;
        }

        void onESDeailsSelect(EsawabDetails esawabDetails)
        {
            try
            {
                if (esawabDetails != null)
                {
                    sawabDetails.Name = esawabDetails.Name;
                    eSawab.EsawabId = esawabDetails.Id;
                    // user.DepartmentId = esawabDetails.Id;
                }
            }
            catch (Exception ex)
            {
                throw;
            }

        }

        private async Task<IEnumerable<EsawabDetails>> SearchSawabDetail(string value, CancellationToken cancellationToken)
        {
            await Task.Delay(0);
            if (string.IsNullOrEmpty(value))
                return sawabDetailsList;
            return sawabDetailsList.Where(x => x.Name.Contains(value, StringComparison.InvariantCultureIgnoreCase));
        }

        private bool SawabDetailFilterFun(EssaleSawab ES)
        {
            // Use pre-existing conditions to filter
            return ES.Esawab.Name.Contains(searchES, StringComparison.InvariantCultureIgnoreCase);
        }


        /* Unmerged change from project 'UI (net8.0-android)'
        Before:
                private void Submit()
                {
        After:
                private void SubmitAsync()
                {
        */
        private async Task SubmitAsync()
        {
            try
            {
                if (eSawab != null && eSawab.Qty > 0 && eSawab.EsawabId > 0)
                {
                    if (eSawab.Id>0)
                    {
                        eSawab.UpdatedById = UserSession.Id; 
                    }
                    else
                    {
                        eSawab.CreatedById = UserSession.Id; 
                    }

                    var result = await _essaleSawabRepoUI.Create("EssaleSawab/Create", eSawab);

                    if (result.Id > 0)
                    {
                        Snackbar.Add("Your Essal e Sawab Has been Successfully Submited", Severity.Success);
                        navigation.NavigateTo("/addesawab");
                    }
                }
                else
                {
                    Snackbar.Add("You have not Selected any Details Or Count", Severity.Info);
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        private void OpenDialog()
        {

            if (!String.IsNullOrEmpty(sawabDetails.Name) && eSawab.Qty > 0)
            {
                _visible = true;
            }
            else
            {
                Snackbar.Add("You have not Selected any Details Or Count", Severity.Info);

            }
        }


    }
}
