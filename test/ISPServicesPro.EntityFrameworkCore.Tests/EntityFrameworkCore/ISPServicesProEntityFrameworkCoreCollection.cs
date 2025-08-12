using Xunit;

namespace ISPServicesPro.EntityFrameworkCore;

[CollectionDefinition(ISPServicesProTestConsts.CollectionDefinitionName)]
public class ISPServicesProEntityFrameworkCoreCollection : ICollectionFixture<ISPServicesProEntityFrameworkCoreFixture>
{

}
