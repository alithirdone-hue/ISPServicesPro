using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using JetBrains.Annotations;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Services;
using Volo.Abp.Data;

namespace ISPServicesPro.Regions
{
    public abstract class RegionManagerBase : DomainService
    {
        protected IRegionRepository _regionRepository;

        public RegionManagerBase(IRegionRepository regionRepository)
        {
            _regionRepository = regionRepository;
        }

        public virtual async Task<Region> CreateAsync(
        Guid provinceId, string name, int order, bool isActive)
        {
            Check.NotNull(provinceId, nameof(provinceId));
            Check.NotNullOrWhiteSpace(name, nameof(name));

            var region = new Region(
             GuidGenerator.Create(),
             provinceId, name, order, isActive
             );

            return await _regionRepository.InsertAsync(region);
        }

        public virtual async Task<Region> UpdateAsync(
            Guid id,
            Guid provinceId, string name, int order, bool isActive, [CanBeNull] string? concurrencyStamp = null
        )
        {
            Check.NotNull(provinceId, nameof(provinceId));
            Check.NotNullOrWhiteSpace(name, nameof(name));

            var region = await _regionRepository.GetAsync(id);

            region.ProvinceId = provinceId;
            region.Name = name;
            region.Order = order;
            region.IsActive = isActive;

            region.SetConcurrencyStampIfNotNull(concurrencyStamp);
            return await _regionRepository.UpdateAsync(region);
        }

    }
}