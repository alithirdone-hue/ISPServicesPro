using ISPServicesPro.Localization;
using Volo.Abp.AspNetCore.Components;

namespace ISPServicesPro.Blazor;

public abstract class ISPServicesProComponentBase : AbpComponentBase
{
    protected ISPServicesProComponentBase()
    {
        LocalizationResource = typeof(ISPServicesProResource);
    }
}
