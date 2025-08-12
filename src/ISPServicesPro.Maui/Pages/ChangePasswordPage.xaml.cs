using ISPServicesPro.Maui.ViewModels;
using Volo.Abp.DependencyInjection;

namespace ISPServicesPro.Maui.Pages;

public partial class ChangePasswordPage : ContentPage, ITransientDependency
{
	public ChangePasswordPage(ChangePasswordViewModel vm)
	{
		BindingContext = vm;
		InitializeComponent();
	}
}