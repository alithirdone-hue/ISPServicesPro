using ISPServicesPro.Maui.ViewModels;
using Volo.Abp.DependencyInjection;

namespace ISPServicesPro.Maui.Pages;

public partial class TenantEditPage : ContentPage, ITransientDependency
{
	public TenantEditPage(TenantEditViewModel vm)
	{
		BindingContext = vm;
		InitializeComponent();
	}
}
