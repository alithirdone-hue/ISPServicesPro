using Volo.Abp.Modularity;

namespace ISPServicesPro;

[DependsOn(
    typeof(ISPServicesProApplicationModule),
    typeof(ISPServicesProDomainTestModule)
)]
public class ISPServicesProApplicationTestModule : AbpModule
{

}
