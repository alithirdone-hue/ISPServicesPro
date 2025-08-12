using Volo.Abp.Modularity;

namespace ISPServicesPro;

[DependsOn(
    typeof(ISPServicesProDomainModule),
    typeof(ISPServicesProTestBaseModule)
)]
public class ISPServicesProDomainTestModule : AbpModule
{

}
