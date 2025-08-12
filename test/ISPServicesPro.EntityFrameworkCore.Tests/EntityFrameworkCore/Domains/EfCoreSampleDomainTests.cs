using ISPServicesPro.Samples;
using Xunit;

namespace ISPServicesPro.EntityFrameworkCore.Domains;

[Collection(ISPServicesProTestConsts.CollectionDefinitionName)]
public class EfCoreSampleDomainTests : SampleDomainTests<ISPServicesProEntityFrameworkCoreTestModule>
{

}
