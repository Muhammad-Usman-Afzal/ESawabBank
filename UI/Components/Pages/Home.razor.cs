using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UI.Components.Pages;

public partial class Home
{

    AppUsers UserSession;
    private bool _processing = false;

    int DroodCount, kalmacount, QuranCount;

   List<EssaleSawab> eSawablist = new List<EssaleSawab>();
   List<UserTask> Tasklist = new List<UserTask>();

    protected override async Task OnInitializedAsync()
    {
        try
        {
            _processing = true;
            _ = InvokeAsync(StateHasChanged);

            if (true || UserSession != null)
            {
                if(eSawablist.Count > 0)
                {
                DroodCount = eSawablist.Where(x=>x.Esawab.Name == "Drood pak").Count();
                kalmacount = eSawablist.Where(x=>x.Esawab.Name == "Kalma e Tayaba").Count();
                QuranCount = eSawablist.Where(x=>x.Esawab.Name == "Astagfar").Count();
                }
                else
                {
                    DroodCount = 60850054;
                    kalmacount = 80984600;
                    QuranCount = 10750;
                }
            }
            _processing = false;
        }
        catch (Exception ex)
        {
            UILogger.WriteLog(ex);
        }
        return;
    }
}
