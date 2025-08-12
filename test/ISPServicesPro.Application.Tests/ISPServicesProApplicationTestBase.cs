using Volo.Abp.Modularity;

namespace ISPServicesPro;

public abstract class ISPServicesProApplicationTestBase<TStartupModule> : ISPServicesProTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
