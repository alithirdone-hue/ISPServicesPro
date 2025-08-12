using System.Threading.Tasks;

namespace ISPServicesPro.Data;

public interface IISPServicesProDbSchemaMigrator
{
    Task MigrateAsync();
}
