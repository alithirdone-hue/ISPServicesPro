using ISPServicesPro.EntityFrameworkCore;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;

namespace ISPServicesPro.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(ISPServicesProEntityFrameworkCoreModule),
    typeof(ISPServicesProApplicationContractsModule)
)]
public class ISPServicesProDbMigratorModule : AbpModule
{
}
