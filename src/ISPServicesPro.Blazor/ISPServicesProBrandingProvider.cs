using Microsoft.Extensions.Localization;
using ISPServicesPro.Localization;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Ui.Branding;

namespace ISPServicesPro;

[Dependency(ReplaceServices = true)]
public class ISPServicesProBrandingProvider : DefaultBrandingProvider
{
    private IStringLocalizer<ISPServicesProResource> _localizer;

    public ISPServicesProBrandingProvider(IStringLocalizer<ISPServicesProResource> localizer)
    {
        _localizer = localizer;
    }

    public override string AppName => _localizer["AppName"];
}
