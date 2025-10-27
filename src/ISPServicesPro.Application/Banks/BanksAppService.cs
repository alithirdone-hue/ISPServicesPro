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
using ISPServicesPro.Banks;
using MiniExcelLibs;
using Volo.Abp.Content;
using Volo.Abp.Authorization;
using Volo.Abp.Caching;
using Microsoft.Extensions.Caching.Distributed;
using ISPServicesPro.Shared;

namespace ISPServicesPro.Banks
{

    [Authorize(ISPServicesProPermissions.Banks.Default)]
    public abstract class BanksAppServiceBase : ISPServicesProAppService
    {
        protected IDistributedCache<BankDownloadTokenCacheItem, string> _downloadTokenCache;
        protected IBankRepository _bankRepository;
        protected BankManager _bankManager;

        public BanksAppServiceBase(IBankRepository bankRepository, BankManager bankManager, IDistributedCache<BankDownloadTokenCacheItem, string> downloadTokenCache)
        {
            _downloadTokenCache = downloadTokenCache;
            _bankRepository = bankRepository;
            _bankManager = bankManager;

        }

        public virtual async Task<PagedResultDto<BankDto>> GetListAsync(GetBanksInput input)
        {
            var totalCount = await _bankRepository.GetCountAsync(input.FilterText, input.Name, input.OrderMin, input.OrderMax, input.IsActive);
            var items = await _bankRepository.GetListAsync(input.FilterText, input.Name, input.OrderMin, input.OrderMax, input.IsActive, input.Sorting, input.MaxResultCount, input.SkipCount);

            return new PagedResultDto<BankDto>
            {
                TotalCount = totalCount,
                Items = ObjectMapper.Map<List<Bank>, List<BankDto>>(items)
            };
        }

        public virtual async Task<BankDto> GetAsync(Guid id)
        {
            return ObjectMapper.Map<Bank, BankDto>(await _bankRepository.GetAsync(id));
        }

        [Authorize(ISPServicesProPermissions.Banks.Delete)]
        public virtual async Task DeleteAsync(Guid id)
        {
            await _bankRepository.DeleteAsync(id);
        }

        [Authorize(ISPServicesProPermissions.Banks.Create)]
        public virtual async Task<BankDto> CreateAsync(BankCreateDto input)
        {

            var bank = await _bankManager.CreateAsync(
            input.Name, input.Order, input.IsActive
            );

            return ObjectMapper.Map<Bank, BankDto>(bank);
        }

        [Authorize(ISPServicesProPermissions.Banks.Edit)]
        public virtual async Task<BankDto> UpdateAsync(Guid id, BankUpdateDto input)
        {

            var bank = await _bankManager.UpdateAsync(
            id,
            input.Name, input.Order, input.IsActive, input.ConcurrencyStamp
            );

            return ObjectMapper.Map<Bank, BankDto>(bank);
        }

        [AllowAnonymous]
        public virtual async Task<IRemoteStreamContent> GetListAsExcelFileAsync(BankExcelDownloadDto input)
        {
            var downloadToken = await _downloadTokenCache.GetAsync(input.DownloadToken);
            if (downloadToken == null || input.DownloadToken != downloadToken.Token)
            {
                throw new AbpAuthorizationException("Invalid download token: " + input.DownloadToken);
            }

            var items = await _bankRepository.GetListAsync(input.FilterText, input.Name, input.OrderMin, input.OrderMax, input.IsActive);

            var memoryStream = new MemoryStream();
            await memoryStream.SaveAsAsync(ObjectMapper.Map<List<Bank>, List<BankExcelDto>>(items));
            memoryStream.Seek(0, SeekOrigin.Begin);

            return new RemoteStreamContent(memoryStream, "Banks.xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
        }

        [Authorize(ISPServicesProPermissions.Banks.Delete)]
        public virtual async Task DeleteByIdsAsync(List<Guid> bankIds)
        {
            await _bankRepository.DeleteManyAsync(bankIds);
        }

        [Authorize(ISPServicesProPermissions.Banks.Delete)]
        public virtual async Task DeleteAllAsync(GetBanksInput input)
        {
            await _bankRepository.DeleteAllAsync(input.FilterText, input.Name, input.OrderMin, input.OrderMax, input.IsActive);
        }
        public virtual async Task<ISPServicesPro.Shared.DownloadTokenResultDto> GetDownloadTokenAsync()
        {
            var token = Guid.NewGuid().ToString("N");

            await _downloadTokenCache.SetAsync(
                token,
                new BankDownloadTokenCacheItem { Token = token },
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