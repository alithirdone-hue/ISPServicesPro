using ISPServicesPro.Maui.ViewModels;
using Volo.Abp.DependencyInjection;

namespace ISPServicesPro.Maui.Pages;

public partial class LoginOrLogoutPage : ContentPage, ITransientDependency
{
	public LoginOrLogoutPage(LoginOrLogoutViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
	}
}