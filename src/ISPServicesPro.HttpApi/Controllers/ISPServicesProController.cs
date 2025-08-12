using ISPServicesPro.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace ISPServicesPro.Controllers;

/* Inherit your controllers from this class.
 */
public abstract class ISPServicesProController : AbpControllerBase
{
    protected ISPServicesProController()
    {
        LocalizationResource = typeof(ISPServicesProResource);
    }
}
