using ISPServicesPro.Localization;
using Volo.Abp.Application.Services;

namespace ISPServicesPro;

/* Inherit your application services from this class.
 */
public abstract class ISPServicesProAppService : ApplicationService
{
    protected ISPServicesProAppService()
    {
        LocalizationResource = typeof(ISPServicesProResource);
    }
}
