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
using ISPServicesPro.Provinces;
using MiniExcelLibs;
using Volo.Abp.Content;
using Volo.Abp.Authorization;
using Volo.Abp.Caching;
using Microsoft.Extensions.Caching.Distributed;
using ISPServicesPro.Shared;

namespace ISPServicesPro.Provinces
{

    [Authorize(ISPServicesProPermissions.Provinces.Default)]
    public abstract class ProvincesAppServiceBase : ISPServicesProAppService
    {
        protected IDistributedCache<ProvinceDownloadTokenCacheItem, string> _downloadTokenCache;
        protected IProvinceRepository _provinceRepository;
        protected ProvinceManager _provinceManager;

        public ProvincesAppServiceBase(IProvinceRepository provinceRepository, ProvinceManager provinceManager, IDistributedCache<ProvinceDownloadTokenCacheItem, string> downloadTokenCache)
        {
            _downloadTokenCache = downloadTokenCache;
            _provinceRepository = provinceRepository;
            _provinceManager = provinceManager;

        }

        public virtual async Task<PagedResultDto<ProvinceDto>> GetListAsync(GetProvincesInput input)
        {
            var totalCount = await _provinceRepository.GetCountAsync(input.FilterText, input.Name, input.OrderMin, input.OrderMax, input.IsActive);
            var items = await _provinceRepository.GetListAsync(input.FilterText, input.Name, input.OrderMin, input.OrderMax, input.IsActive, input.Sorting, input.MaxResultCount, input.SkipCount);

            return new PagedResultDto<ProvinceDto>
            {
                TotalCount = totalCount,
                Items = ObjectMapper.Map<List<Province>, List<ProvinceDto>>(items)
            };
        }

        public virtual async Task<ProvinceDto> GetAsync(Guid id)
        {
            return ObjectMapper.Map<Province, ProvinceDto>(await _provinceRepository.GetAsync(id));
        }

        [Authorize(ISPServicesProPermissions.Provinces.Delete)]
        public virtual async Task DeleteAsync(Guid id)
        {
            await _provinceRepository.DeleteAsync(id);
        }

        [Authorize(ISPServicesProPermissions.Provinces.Create)]
        public virtual async Task<ProvinceDto> CreateAsync(ProvinceCreateDto input)
        {

            var province = await _provinceManager.CreateAsync(
            input.Name, input.Order, input.IsActive
            );

            return ObjectMapper.Map<Province, ProvinceDto>(province);
        }

        [Authorize(ISPServicesProPermissions.Provinces.Edit)]
        public virtual async Task<ProvinceDto> UpdateAsync(Guid id, ProvinceUpdateDto input)
        {

            var province = await _provinceManager.UpdateAsync(
            id,
            input.Name, input.Order, input.IsActive, input.ConcurrencyStamp
            );

            return ObjectMapper.Map<Province, ProvinceDto>(province);
        }

        [AllowAnonymous]
        public virtual async Task<IRemoteStreamContent> GetListAsExcelFileAsync(ProvinceExcelDownloadDto input)
        {
            var downloadToken = await _downloadTokenCache.GetAsync(input.DownloadToken);
            if (downloadToken == null || input.DownloadToken != downloadToken.Token)
            {
                throw new AbpAuthorizationException("Invalid download token: " + input.DownloadToken);
            }

            var items = await _provinceRepository.GetListAsync(input.FilterText, input.Name, input.OrderMin, input.OrderMax, input.IsActive);

            var memoryStream = new MemoryStream();
            await memoryStream.SaveAsAsync(ObjectMapper.Map<List<Province>, List<ProvinceExcelDto>>(items));
            memoryStream.Seek(0, SeekOrigin.Begin);

            return new RemoteStreamContent(memoryStream, "Provinces.xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
        }

        [Authorize(ISPServicesProPermissions.Provinces.Delete)]
        public virtual async Task DeleteByIdsAsync(List<Guid> provinceIds)
        {
            await _provinceRepository.DeleteManyAsync(provinceIds);
        }

        [Authorize(ISPServicesProPermissions.Provinces.Delete)]
        public virtual async Task DeleteAllAsync(GetProvincesInput input)
        {
            await _provinceRepository.DeleteAllAsync(input.FilterText, input.Name, input.OrderMin, input.OrderMax, input.IsActive);
        }
        public virtual async Task<ISPServicesPro.Shared.DownloadTokenResultDto> GetDownloadTokenAsync()
        {
            var token = Guid.NewGuid().ToString("N");

            await _downloadTokenCache.SetAsync(
                token,
                new ProvinceDownloadTokenCacheItem { Token = token },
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