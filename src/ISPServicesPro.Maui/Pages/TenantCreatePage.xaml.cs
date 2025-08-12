using ISPServicesPro.Maui.ViewModels;
using Volo.Abp.DependencyInjection;

namespace ISPServicesPro.Maui.Pages;

public partial class TenantCreatePage : ContentPage, ITransientDependency
{
    public TenantCreatePage(TenantCreateViewModel vm)
    {
        BindingContext = vm;
        InitializeComponent();
    }
}
