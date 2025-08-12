using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ISPServicesPro.Data;
using Volo.Abp.DependencyInjection;

namespace ISPServicesPro.EntityFrameworkCore;

public class EntityFrameworkCoreISPServicesProDbSchemaMigrator
    : IISPServicesProDbSchemaMigrator, ITransientDependency
{
    private readonly IServiceProvider _serviceProvider;

    public EntityFrameworkCoreISPServicesProDbSchemaMigrator(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task MigrateAsync()
    {
        /* We intentionally resolve the ISPServicesProDbContext
         * from IServiceProvider (instead of directly injecting it)
         * to properly get the connection string of the current tenant in the
         * current scope.
         */

        await _serviceProvider
            .GetRequiredService<ISPServicesProDbContext>()
            .Database
            .MigrateAsync();
    }
}
