using ISPServicesPro.Maui.ViewModels;
using Volo.Abp.DependencyInjection;

namespace ISPServicesPro.Maui;

public partial class MainPage : ContentPage, ITransientDependency
{
    public MainPage(
		MainPageViewModel vm)
	{
        BindingContext = vm;
        InitializeComponent();
    }
}