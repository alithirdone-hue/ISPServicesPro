using Shouldly;
using System;
using System.Linq;
using System.Threading.Tasks;
using ISPServicesPro.Provinces;
using ISPServicesPro.EntityFrameworkCore;
using Xunit;

namespace ISPServicesPro.EntityFrameworkCore.Domains.Provinces
{
    public class ProvinceRepositoryTests : ISPServicesProEntityFrameworkCoreTestBase
    {
        private readonly IProvinceRepository _provinceRepository;

        public ProvinceRepositoryTests()
        {
            _provinceRepository = GetRequiredService<IProvinceRepository>();
        }

        [Fact]
        public async Task GetListAsync()
        {
            // Arrange
            await WithUnitOfWorkAsync(async () =>
            {
                // Act
                var result = await _provinceRepository.GetListAsync(
                    name: "34e9f87d55c94e13ad6777b33d37b2a41d4df3af28db40e9b52e63d4aa40f1",
                    isActive: true
                );

                // Assert
                result.Count.ShouldBe(1);
                result.FirstOrDefault().ShouldNotBe(null);
                result.First().Id.ShouldBe(Guid.Parse("f6f12338-fe31-43d3-b999-962c348606fc"));
            });
        }

        [Fact]
        public async Task GetCountAsync()
        {
            // Arrange
            await WithUnitOfWorkAsync(async () =>
            {
                // Act
                var result = await _provinceRepository.GetCountAsync(
                    name: "73c245f7490244c",
                    isActive: true
                );

                // Assert
                result.ShouldBe(1);
            });
        }
    }
}