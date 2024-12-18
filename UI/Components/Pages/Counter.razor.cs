using CommunityToolkit.Maui.Core;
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
        
        
        private MudMessageBox _mudMessageBox;
        private int currentCount = 0;

        private void IncrementCount()
        {
            currentCount++;
        }

        public void SavaAndExitAsync()
        {
            snackbar.Add("Do you want to save", Severity.Success);
            //Navigation.NavigateTo("/addSawabCategories");
        }
        private readonly DialogOptions _closeOnEscape = new() { 
            CloseOnEscapeKey = true ,
            MaxWidth = MaxWidth.Large,
            FullWidth = true
        };

        private async Task OpenDialogAsync(DialogOptions options)
        {
            bool? result;
            //if (_isInline)
            //{
                result = await _mudMessageBox.ShowAsync(options);

            if(result == true)
            {

            }
            else
            {

            }
            //}
            //else
            //{
            //    result = await DialogService.ShowMessageBox(
            //                "Warning",
            //                (MarkupString)"Deleting can <b><i>not</i></b> be undone!",
            //                yesText: "Delete!", cancelText: "Cancel", options: options);
            //}
            //_state = result is null ? "Canceled" : "Deleted!";
            StateHasChanged();
        }
    }
}
