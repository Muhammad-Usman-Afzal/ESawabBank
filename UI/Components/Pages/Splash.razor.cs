using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UI.Components.Pages;

public partial class Splash
{
    [Inject]
    public NavigationManager navigation { get; set; }

    AppUsers UserSession =new AppUsers();
	private bool _showContent = false;

	private void NavigateToLogin()
	{
		navigation.NavigateTo("/login");
	}
	private void NavigateToSignup()
	{
		navigation.NavigateTo("/signup");
	}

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
			if (UserSession != null)
			{
				navigation.NavigateTo("/home");
			}
			else
			{
				await Task.Delay(1000); // 1 seconds delay
				_showContent = true;
				StateHasChanged();
			}
		}
		catch (Exception ex)
		{
			UILogger.WriteLog(ex);
		}
		return;
	}

}
