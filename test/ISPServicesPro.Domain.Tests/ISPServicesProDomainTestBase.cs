using Volo.Abp.Modularity;

namespace ISPServicesPro;

/* Inherit from this class for your domain layer tests. */
public abstract class ISPServicesProDomainTestBase<TStartupModule> : ISPServicesProTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
