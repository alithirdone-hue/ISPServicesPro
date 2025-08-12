using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace ISPServicesPro.Data;

/* This is used if database provider does't define
 * IISPServicesProDbSchemaMigrator implementation.
 */
public class NullISPServicesProDbSchemaMigrator : IISPServicesProDbSchemaMigrator, ITransientDependency
{
    public Task MigrateAsync()
    {
        return Task.CompletedTask;
    }
}
