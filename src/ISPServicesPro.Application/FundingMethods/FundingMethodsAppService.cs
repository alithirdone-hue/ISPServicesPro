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
using ISPServicesPro.FundingMethods;
using MiniExcelLibs;
using Volo.Abp.Content;
using Volo.Abp.Authorization;
using Volo.Abp.Caching;
using Microsoft.Extensions.Caching.Distributed;
using ISPServicesPro.Shared;

namespace ISPServicesPro.FundingMethods
{

    [Authorize(ISPServicesProPermissions.FundingMethods.Default)]
    public abstract class FundingMethodsAppServiceBase : ISPServicesProAppService
    {
        protected IDistributedCache<FundingMethodDownloadTokenCacheItem, string> _downloadTokenCache;
        protected IFundingMethodRepository _fundingMethodRepository;
        protected FundingMethodManager _fundingMethodManager;

        public FundingMethodsAppServiceBase(IFundingMethodRepository fundingMethodRepository, FundingMethodManager fundingMethodManager, IDistributedCache<FundingMethodDownloadTokenCacheItem, string> downloadTokenCache)
        {
            _downloadTokenCache = downloadTokenCache;
            _fundingMethodRepository = fundingMethodRepository;
            _fundingMethodManager = fundingMethodManager;

        }

        public virtual async Task<PagedResultDto<FundingMethodDto>> GetListAsync(GetFundingMethodsInput input)
        {
            var totalCount = await _fundingMethodRepository.GetCountAsync(input.FilterText, input.Title, input.OrderMin, input.OrderMax, input.IsActive);
            var items = await _fundingMethodRepository.GetListAsync(input.FilterText, input.Title, input.OrderMin, input.OrderMax, input.IsActive, input.Sorting, input.MaxResultCount, input.SkipCount);

            return new PagedResultDto<FundingMethodDto>
            {
                TotalCount = totalCount,
                Items = ObjectMapper.Map<List<FundingMethod>, List<FundingMethodDto>>(items)
            };
        }

        public virtual async Task<FundingMethodDto> GetAsync(Guid id)
        {
            return ObjectMapper.Map<FundingMethod, FundingMethodDto>(await _fundingMethodRepository.GetAsync(id));
        }

        [Authorize(ISPServicesProPermissions.FundingMethods.Delete)]
        public virtual async Task DeleteAsync(Guid id)
        {
            await _fundingMethodRepository.DeleteAsync(id);
        }

        [Authorize(ISPServicesProPermissions.FundingMethods.Create)]
        public virtual async Task<FundingMethodDto> CreateAsync(FundingMethodCreateDto input)
        {

            var fundingMethod = await _fundingMethodManager.CreateAsync(
            input.Title, input.Order, input.IsActive
            );

            return ObjectMapper.Map<FundingMethod, FundingMethodDto>(fundingMethod);
        }

        [Authorize(ISPServicesProPermissions.FundingMethods.Edit)]
        public virtual async Task<FundingMethodDto> UpdateAsync(Guid id, FundingMethodUpdateDto input)
        {

            var fundingMethod = await _fundingMethodManager.UpdateAsync(
            id,
            input.Title, input.Order, input.IsActive, input.ConcurrencyStamp
            );

            return ObjectMapper.Map<FundingMethod, FundingMethodDto>(fundingMethod);
        }

        [AllowAnonymous]
        public virtual async Task<IRemoteStreamContent> GetListAsExcelFileAsync(FundingMethodExcelDownloadDto input)
        {
            var downloadToken = await _downloadTokenCache.GetAsync(input.DownloadToken);
            if (downloadToken == null || input.DownloadToken != downloadToken.Token)
            {
                throw new AbpAuthorizationException("Invalid download token: " + input.DownloadToken);
            }

            var items = await _fundingMethodRepository.GetListAsync(input.FilterText, input.Title, input.OrderMin, input.OrderMax, input.IsActive);

            var memoryStream = new MemoryStream();
            await memoryStream.SaveAsAsync(ObjectMapper.Map<List<FundingMethod>, List<FundingMethodExcelDto>>(items));
            memoryStream.Seek(0, SeekOrigin.Begin);

            return new RemoteStreamContent(memoryStream, "FundingMethods.xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
        }

        [Authorize(ISPServicesProPermissions.FundingMethods.Delete)]
        public virtual async Task DeleteByIdsAsync(List<Guid> fundingmethodIds)
        {
            await _fundingMethodRepository.DeleteManyAsync(fundingmethodIds);
        }

        [Authorize(ISPServicesProPermissions.FundingMethods.Delete)]
        public virtual async Task DeleteAllAsync(GetFundingMethodsInput input)
        {
            await _fundingMethodRepository.DeleteAllAsync(input.FilterText, input.Title, input.OrderMin, input.OrderMax, input.IsActive);
        }
        public virtual async Task<ISPServicesPro.Shared.DownloadTokenResultDto> GetDownloadTokenAsync()
        {
            var token = Guid.NewGuid().ToString("N");

            await _downloadTokenCache.SetAsync(
                token,
                new FundingMethodDownloadTokenCacheItem { Token = token },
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