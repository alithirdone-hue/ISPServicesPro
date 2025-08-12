using CommunityToolkit.Mvvm.Input;
using Volo.Abp.DependencyInjection;

namespace ISPServicesPro.Maui.ViewModels;

public partial class MainPageViewModel : ISPServicesProViewModelBase, ITransientDependency
{
    public MainPageViewModel()
    {
    }

    [RelayCommand]
    async Task SeeAllUsers()
    {
        await Shell.Current.GoToAsync("///users");
    }
}
