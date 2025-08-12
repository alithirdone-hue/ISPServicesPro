using ISPServicesPro.Samples;
using Xunit;

namespace ISPServicesPro.EntityFrameworkCore.Applications;

[Collection(ISPServicesProTestConsts.CollectionDefinitionName)]
public class EfCoreSampleAppServiceTests : SampleAppServiceTests<ISPServicesProEntityFrameworkCoreTestModule>
{

}
