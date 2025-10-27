using ISPServicesPro.Shared;
using ISPServicesPro.Provinces;
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq.Dynamic.Core;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;
using ISPServicesPro.Permissions;
using ISPServicesPro.Regions;
using MiniExcelLibs;
using Volo.Abp.Content;
using Volo.Abp.Authorization;
using Volo.Abp.Caching;
using Microsoft.Extensions.Caching.Distributed;
using ISPServicesPro.Shared;

namespace ISPServicesPro.Regions
{

    [Authorize(ISPServicesProPermissions.Regions.Default)]
    public abstract class RegionsAppServiceBase : ISPServicesProAppService
    {
        protected IDistributedCache<RegionDownloadTokenCacheItem, string> _downloadTokenCache;
        protected IRegionRepository _regionRepository;
        protected RegionManager _regionManager;

        protected IRepository<ISPServicesPro.Provinces.Province, Guid> _provinceRepository;

        public RegionsAppServiceBase(IRegionRepository regionRepository, RegionManager regionManager, IDistributedCache<RegionDownloadTokenCacheItem, string> downloadTokenCache, IRepository<ISPServicesPro.Provinces.Province, Guid> provinceRepository)
        {
            _downloadTokenCache = downloadTokenCache;
            _regionRepository = regionRepository;
            _regionManager = regionManager; _provinceRepository = provinceRepository;

        }

        public virtual async Task<PagedResultDto<RegionWithNavigationPropertiesDto>> GetListAsync(GetRegionsInput input)
        {
            var totalCount = await _regionRepository.GetCountAsync(input.FilterText, input.Name, input.OrderMin, input.OrderMax, input.IsActive, input.ProvinceId);
            var items = await _regionRepository.GetListWithNavigationPropertiesAsync(input.FilterText, input.Name, input.OrderMin, input.OrderMax, input.IsActive, input.ProvinceId, input.Sorting, input.MaxResultCount, input.SkipCount);

            return new PagedResultDto<RegionWithNavigationPropertiesDto>
            {
                TotalCount = totalCount,
                Items = ObjectMapper.Map<List<RegionWithNavigationProperties>, List<RegionWithNavigationPropertiesDto>>(items)
            };
        }

        public virtual async Task<RegionWithNavigationPropertiesDto> GetWithNavigationPropertiesAsync(Guid id)
        {
            return ObjectMapper.Map<RegionWithNavigationProperties, RegionWithNavigationPropertiesDto>
                (await _regionRepository.GetWithNavigationPropertiesAsync(id));
        }

        public virtual async Task<RegionDto> GetAsync(Guid id)
        {
            return ObjectMapper.Map<Region, RegionDto>(await _regionRepository.GetAsync(id));
        }

        public virtual async Task<PagedResultDto<LookupDto<Guid>>> GetProvinceLookupAsync(LookupRequestDto input)
        {
            var query = (await _provinceRepository.GetQueryableAsync())
                .WhereIf(!string.IsNullOrWhiteSpace(input.Filter),
                    x => x.Name != null &&
                         x.Name.Contains(input.Filter));

            var lookupData = await query.PageBy(input.SkipCount, input.MaxResultCount).ToDynamicListAsync<ISPServicesPro.Provinces.Province>();
            var totalCount = query.Count();
            return new PagedResultDto<LookupDto<Guid>>
            {
                TotalCount = totalCount,
                Items = ObjectMapper.Map<List<ISPServicesPro.Provinces.Province>, List<LookupDto<Guid>>>(lookupData)
            };
        }

        [Authorize(ISPServicesProPermissions.Regions.Delete)]
        public virtual async Task DeleteAsync(Guid id)
        {
            await _regionRepository.DeleteAsync(id);
        }

        [Authorize(ISPServicesProPermissions.Regions.Create)]
        public virtual async Task<RegionDto> CreateAsync(RegionCreateDto input)
        {
            if (input.ProvinceId == default)
            {
                throw new UserFriendlyException(L["The {0} field is required.", L["Province"]]);
            }

            var region = await _regionManager.CreateAsync(
            input.ProvinceId, input.Name, input.Order, input.IsActive
            );

            return ObjectMapper.Map<Region, RegionDto>(region);
        }

        [Authorize(ISPServicesProPermissions.Regions.Edit)]
        public virtual async Task<RegionDto> UpdateAsync(Guid id, RegionUpdateDto input)
        {
            if (input.ProvinceId == default)
            {
                throw new UserFriendlyException(L["The {0} field is required.", L["Province"]]);
            }

            var region = await _regionManager.UpdateAsync(
            id,
            input.ProvinceId, input.Name, input.Order, input.IsActive, input.ConcurrencyStamp
            );

            return ObjectMapper.Map<Region, RegionDto>(region);
        }

        [AllowAnonymous]
        public virtual async Task<IRemoteStreamContent> GetListAsExcelFileAsync(RegionExcelDownloadDto input)
        {
            var downloadToken = await _downloadTokenCache.GetAsync(input.DownloadToken);
            if (downloadToken == null || input.DownloadToken != downloadToken.Token)
            {
                throw new AbpAuthorizationException("Invalid download token: " + input.DownloadToken);
            }

            var regions = await _regionRepository.GetListWithNavigationPropertiesAsync(input.FilterText, input.Name, input.OrderMin, input.OrderMax, input.IsActive, input.ProvinceId);
            var items = regions.Select(item => new
            {
                Name = item.Region.Name,
                Order = item.Region.Order,
                IsActive = item.Region.IsActive,

                Province = item.Province?.Name,

            });

            var memoryStream = new MemoryStream();
            await memoryStream.SaveAsAsync(items);
            memoryStream.Seek(0, SeekOrigin.Begin);

            return new RemoteStreamContent(memoryStream, "Regions.xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
        }

        [Authorize(ISPServicesProPermissions.Regions.Delete)]
        public virtual async Task DeleteByIdsAsync(List<Guid> regionIds)
        {
            await _regionRepository.DeleteManyAsync(regionIds);
        }

        [Authorize(ISPServicesProPermissions.Regions.Delete)]
        public virtual async Task DeleteAllAsync(GetRegionsInput input)
        {
            await _regionRepository.DeleteAllAsync(input.FilterText, input.Name, input.OrderMin, input.OrderMax, input.IsActive, input.ProvinceId);
        }
        public virtual async Task<ISPServicesPro.Shared.DownloadTokenResultDto> GetDownloadTokenAsync()
        {
            var token = Guid.NewGuid().ToString("N");

            await _downloadTokenCache.SetAsync(
                token,
                new RegionDownloadTokenCacheItem { Token = token },
                new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(30)
                });

            return new ISPServicesPro.Shared.DownloadTokenResultDto
            {
                Token = token
            };
        }
    }
}