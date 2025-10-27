using ISPServicesPro.Shared;
using ISPServicesPro.Banks;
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
using ISPServicesPro.BankBranches;
using MiniExcelLibs;
using Volo.Abp.Content;
using Volo.Abp.Authorization;
using Volo.Abp.Caching;
using Microsoft.Extensions.Caching.Distributed;
using ISPServicesPro.Shared;

namespace ISPServicesPro.BankBranches
{

    [Authorize(ISPServicesProPermissions.BankBranches.Default)]
    public abstract class BankBranchesAppServiceBase : ISPServicesProAppService
    {
        protected IDistributedCache<BankBranchDownloadTokenCacheItem, string> _downloadTokenCache;
        protected IBankBranchRepository _bankBranchRepository;
        protected BankBranchManager _bankBranchManager;

        protected IRepository<ISPServicesPro.Banks.Bank, Guid> _bankRepository;

        public BankBranchesAppServiceBase(IBankBranchRepository bankBranchRepository, BankBranchManager bankBranchManager, IDistributedCache<BankBranchDownloadTokenCacheItem, string> downloadTokenCache, IRepository<ISPServicesPro.Banks.Bank, Guid> bankRepository)
        {
            _downloadTokenCache = downloadTokenCache;
            _bankBranchRepository = bankBranchRepository;
            _bankBranchManager = bankBranchManager; _bankRepository = bankRepository;

        }

        public virtual async Task<PagedResultDto<BankBranchWithNavigationPropertiesDto>> GetListAsync(GetBankBranchesInput input)
        {
            var totalCount = await _bankBranchRepository.GetCountAsync(input.FilterText, input.Name, input.Address, input.OrderMin, input.OrderMax, input.IsActive, input.BankId);
            var items = await _bankBranchRepository.GetListWithNavigationPropertiesAsync(input.FilterText, input.Name, input.Address, input.OrderMin, input.OrderMax, input.IsActive, input.BankId, input.Sorting, input.MaxResultCount, input.SkipCount);

            return new PagedResultDto<BankBranchWithNavigationPropertiesDto>
            {
                TotalCount = totalCount,
                Items = ObjectMapper.Map<List<BankBranchWithNavigationProperties>, List<BankBranchWithNavigationPropertiesDto>>(items)
            };
        }

        public virtual async Task<BankBranchWithNavigationPropertiesDto> GetWithNavigationPropertiesAsync(Guid id)
        {
            return ObjectMapper.Map<BankBranchWithNavigationProperties, BankBranchWithNavigationPropertiesDto>
                (await _bankBranchRepository.GetWithNavigationPropertiesAsync(id));
        }

        public virtual async Task<BankBranchDto> GetAsync(Guid id)
        {
            return ObjectMapper.Map<BankBranch, BankBranchDto>(await _bankBranchRepository.GetAsync(id));
        }

        public virtual async Task<PagedResultDto<LookupDto<Guid>>> GetBankLookupAsync(LookupRequestDto input)
        {
            var query = (await _bankRepository.GetQueryableAsync())
                .WhereIf(!string.IsNullOrWhiteSpace(input.Filter),
                    x => x.Name != null &&
                         x.Name.Contains(input.Filter));

            var lookupData = await query.PageBy(input.SkipCount, input.MaxResultCount).ToDynamicListAsync<ISPServicesPro.Banks.Bank>();
            var totalCount = query.Count();
            return new PagedResultDto<LookupDto<Guid>>
            {
                TotalCount = totalCount,
                Items = ObjectMapper.Map<List<ISPServicesPro.Banks.Bank>, List<LookupDto<Guid>>>(lookupData)
            };
        }

        [Authorize(ISPServicesProPermissions.BankBranches.Delete)]
        public virtual async Task DeleteAsync(Guid id)
        {
            await _bankBranchRepository.DeleteAsync(id);
        }

        [Authorize(ISPServicesProPermissions.BankBranches.Create)]
        public virtual async Task<BankBranchDto> CreateAsync(BankBranchCreateDto input)
        {
            if (input.BankId == default)
            {
                throw new UserFriendlyException(L["The {0} field is required.", L["Bank"]]);
            }

            var bankBranch = await _bankBranchManager.CreateAsync(
            input.BankId, input.Name, input.Address, input.Order, input.IsActive
            );

            return ObjectMapper.Map<BankBranch, BankBranchDto>(bankBranch);
        }

        [Authorize(ISPServicesProPermissions.BankBranches.Edit)]
        public virtual async Task<BankBranchDto> UpdateAsync(Guid id, BankBranchUpdateDto input)
        {
            if (input.BankId == default)
            {
                throw new UserFriendlyException(L["The {0} field is required.", L["Bank"]]);
            }

            var bankBranch = await _bankBranchManager.UpdateAsync(
            id,
            input.BankId, input.Name, input.Address, input.Order, input.IsActive, input.ConcurrencyStamp
            );

            return ObjectMapper.Map<BankBranch, BankBranchDto>(bankBranch);
        }

        [AllowAnonymous]
        public virtual async Task<IRemoteStreamContent> GetListAsExcelFileAsync(BankBranchExcelDownloadDto input)
        {
            var downloadToken = await _downloadTokenCache.GetAsync(input.DownloadToken);
            if (downloadToken == null || input.DownloadToken != downloadToken.Token)
            {
                throw new AbpAuthorizationException("Invalid download token: " + input.DownloadToken);
            }

            var bankBranches = await _bankBranchRepository.GetListWithNavigationPropertiesAsync(input.FilterText, input.Name, input.Address, input.OrderMin, input.OrderMax, input.IsActive, input.BankId);
            var items = bankBranches.Select(item => new
            {
                Name = item.BankBranch.Name,
                Address = item.BankBranch.Address,
                Order = item.BankBranch.Order,
                IsActive = item.BankBranch.IsActive,

                Bank = item.Bank?.Name,

            });

            var memoryStream = new MemoryStream();
            await memoryStream.SaveAsAsync(items);
            memoryStream.Seek(0, SeekOrigin.Begin);

            return new RemoteStreamContent(memoryStream, "BankBranches.xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
        }

        [Authorize(ISPServicesProPermissions.BankBranches.Delete)]
        public virtual async Task DeleteByIdsAsync(List<Guid> bankbranchIds)
        {
            await _bankBranchRepository.DeleteManyAsync(bankbranchIds);
        }

        [Authorize(ISPServicesProPermissions.BankBranches.Delete)]
        public virtual async Task DeleteAllAsync(GetBankBranchesInput input)
        {
            await _bankBranchRepository.DeleteAllAsync(input.FilterText, input.Name, input.Address, input.OrderMin, input.OrderMax, input.IsActive, input.BankId);
        }
        public virtual async Task<ISPServicesPro.Shared.DownloadTokenResultDto> GetDownloadTokenAsync()
        {
            var token = Guid.NewGuid().ToString("N");

            await _downloadTokenCache.SetAsync(
                token,
                new BankBranchDownloadTokenCacheItem { Token = token },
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