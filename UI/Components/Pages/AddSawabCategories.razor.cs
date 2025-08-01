using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MudBlazor;

namespace UI.Components.Pages
{
    public partial class AddSawabCategories
    {
        [Inject]
        public NavigationManager navigation { get; set; }
        [Inject]
        public ISnackbar Snackbar { get; set; }
        [Inject]
        public IEsawabSubCategoryRepoUI _esawabSubCategoryRepoUI { get; set; }
        [Inject]
        public ILocalStorageService _localStorage { get; set; }

        [Parameter]
        public int Cat { get; set; }
        AppUsers UserSession=new AppUsers();
        private bool _processing = false;
        List<EsawabSubCategory> esawabSubCatList = new List<EsawabSubCategory>();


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

                if (true || UserSession != null)
                {
                    esawabSubCatList = await _esawabSubCategoryRepoUI.GetAll("EsawabSubCategory/GetEsawabSubCategoryByCategory?CatId=" + Cat) ?? new List<EsawabSubCategory>();
                    esawabSubCatList = esawabSubCatList.Where(x => x.CreatedById == UserSession.Id).ToList();
				}
                _processing = false;
            }
            catch (Exception ex)
            {
                UILogger.WriteLog(ex);
            }
            return;
        }
        private void NavigateToUpload(int SubCat)
        {
            navigation.NavigateTo($"/uploadSawabFile/{SubCat}");

        }

    }
}
