using System;
using System.Linq;
using Shouldly;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Modularity;
using Xunit;

namespace ISPServicesPro.Provinces
{
    public abstract class ProvincesAppServiceTests<TStartupModule> : ISPServicesProApplicationTestBase<TStartupModule>
        where TStartupModule : IAbpModule
    {
        private readonly IProvincesAppService _provincesAppService;
        private readonly IRepository<Province, Guid> _provinceRepository;

        public ProvincesAppServiceTests()
        {
            _provincesAppService = GetRequiredService<IProvincesAppService>();
            _provinceRepository = GetRequiredService<IRepository<Province, Guid>>();
        }

        [Fact]
        public async Task GetListAsync()
        {
            // Act
            var result = await _provincesAppService.GetListAsync(new GetProvincesInput());

            // Assert
            result.TotalCount.ShouldBe(2);
            result.Items.Count.ShouldBe(2);
            result.Items.Any(x => x.Id == Guid.Parse("f6f12338-fe31-43d3-b999-962c348606fc")).ShouldBe(true);
            result.Items.Any(x => x.Id == Guid.Parse("4cf3469e-9b91-4da9-9014-c575c8d232bd")).ShouldBe(true);
        }

        [Fact]
        public async Task GetAsync()
        {
            // Act
            var result = await _provincesAppService.GetAsync(Guid.Parse("f6f12338-fe31-43d3-b999-962c348606fc"));

            // Assert
            result.ShouldNotBeNull();
            result.Id.ShouldBe(Guid.Parse("f6f12338-fe31-43d3-b999-962c348606fc"));
        }

        [Fact]
        public async Task CreateAsync()
        {
            // Arrange
            var input = new ProvinceCreateDto
            {
                Name = "0133a7b55b324461b80e88ad076276d7bfb7333585d848ed893d59dd0",
                Order = 584548041,
                IsActive = true
            };

            // Act
            var serviceResult = await _provincesAppService.CreateAsync(input);

            // Assert
            var result = await _provinceRepository.FindAsync(c => c.Id == serviceResult.Id);

            result.ShouldNotBe(null);
            result.Name.ShouldBe("0133a7b55b324461b80e88ad076276d7bfb7333585d848ed893d59dd0");
            result.Order.ShouldBe(584548041);
            result.IsActive.ShouldBe(true);
        }

        [Fact]
        public async Task UpdateAsync()
        {
            // Arrange
            var input = new ProvinceUpdateDto()
            {
                Name = "19c2a954b48e4b1f8f93133e47c8de828eb1170f591b4ff9b359269993b4970",
                Order = 2111765251,
                IsActive = true
            };

            // Act
            var serviceResult = await _provincesAppService.UpdateAsync(Guid.Parse("f6f12338-fe31-43d3-b999-962c348606fc"), input);

            // Assert
            var result = await _provinceRepository.FindAsync(c => c.Id == serviceResult.Id);

            result.ShouldNotBe(null);
            result.Name.ShouldBe("19c2a954b48e4b1f8f93133e47c8de828eb1170f591b4ff9b359269993b4970");
            result.Order.ShouldBe(2111765251);
            result.IsActive.ShouldBe(true);
        }

        [Fact]
        public async Task DeleteAsync()
        {
            // Act
            await _provincesAppService.DeleteAsync(Guid.Parse("f6f12338-fe31-43d3-b999-962c348606fc"));

            // Assert
            var result = await _provinceRepository.FindAsync(c => c.Id == Guid.Parse("f6f12338-fe31-43d3-b999-962c348606fc"));

            result.ShouldBeNull();
        }
    }
}