using ISPServicesPro.Shared;
using ISPServicesPro.People;
using ISPServicesPro.FundingMethods;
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
using ISPServicesPro.MoneyTransactions;
using MiniExcelLibs;
using Volo.Abp.Content;
using Volo.Abp.Authorization;
using Volo.Abp.Caching;
using Microsoft.Extensions.Caching.Distributed;
using ISPServicesPro.Shared;

namespace ISPServicesPro.MoneyTransactions
{

    [Authorize(ISPServicesProPermissions.MoneyTransactions.Default)]
    public abstract class MoneyTransactionsAppServiceBase : ISPServicesProAppService
    {
        protected IDistributedCache<MoneyTransactionDownloadTokenCacheItem, string> _downloadTokenCache;
        protected IMoneyTransactionRepository _moneyTransactionRepository;
        protected MoneyTransactionManager _moneyTransactionManager;

        protected IRepository<ISPServicesPro.FundingMethods.FundingMethod, Guid> _fundingMethodRepository;
        protected IRepository<ISPServicesPro.People.Person, Guid> _personRepository;

        public MoneyTransactionsAppServiceBase(IMoneyTransactionRepository moneyTransactionRepository, MoneyTransactionManager moneyTransactionManager, IDistributedCache<MoneyTransactionDownloadTokenCacheItem, string> downloadTokenCache, IRepository<ISPServicesPro.FundingMethods.FundingMethod, Guid> fundingMethodRepository, IRepository<ISPServicesPro.People.Person, Guid> personRepository)
        {
            _downloadTokenCache = downloadTokenCache;
            _moneyTransactionRepository = moneyTransactionRepository;
            _moneyTransactionManager = moneyTransactionManager; _fundingMethodRepository = fundingMethodRepository;
            _personRepository = personRepository;

        }

        public virtual async Task<PagedResultDto<MoneyTransactionWithNavigationPropertiesDto>> GetListAsync(GetMoneyTransactionsInput input)
        {
            var totalCount = await _moneyTransactionRepository.GetCountAsync(input.FilterText, input.ValueMin, input.ValueMax, input.CreditBeforeMin, input.CreditBeforeMax, input.CreditAfterMin, input.CreditAfterMax, input.Notes, input.SmsStatus, input.Msg, input.FundingMethodId, input.PersonId);
            var items = await _moneyTransactionRepository.GetListWithNavigationPropertiesAsync(input.FilterText, input.ValueMin, input.ValueMax, input.CreditBeforeMin, input.CreditBeforeMax, input.CreditAfterMin, input.CreditAfterMax, input.Notes, input.SmsStatus, input.Msg, input.FundingMethodId, input.PersonId, input.Sorting, input.MaxResultCount, input.SkipCount);

            return new PagedResultDto<MoneyTransactionWithNavigationPropertiesDto>
            {
                TotalCount = totalCount,
                Items = ObjectMapper.Map<List<MoneyTransactionWithNavigationProperties>, List<MoneyTransactionWithNavigationPropertiesDto>>(items)
            };
        }

        public virtual async Task<MoneyTransactionWithNavigationPropertiesDto> GetWithNavigationPropertiesAsync(Guid id)
        {
            return ObjectMapper.Map<MoneyTransactionWithNavigationProperties, MoneyTransactionWithNavigationPropertiesDto>
                (await _moneyTransactionRepository.GetWithNavigationPropertiesAsync(id));
        }

        public virtual async Task<MoneyTransactionDto> GetAsync(Guid id)
        {
            return ObjectMapper.Map<MoneyTransaction, MoneyTransactionDto>(await _moneyTransactionRepository.GetAsync(id));
        }

        public virtual async Task<PagedResultDto<LookupDto<Guid>>> GetFundingMethodLookupAsync(LookupRequestDto input)
        {
            var query = (await _fundingMethodRepository.GetQueryableAsync())
                .WhereIf(!string.IsNullOrWhiteSpace(input.Filter),
                    x => x.Title != null &&
                         x.Title.Contains(input.Filter));

            var lookupData = await query.PageBy(input.SkipCount, input.MaxResultCount).ToDynamicListAsync<ISPServicesPro.FundingMethods.FundingMethod>();
            var totalCount = query.Count();
            return new PagedResultDto<LookupDto<Guid>>
            {
                TotalCount = totalCount,
                Items = ObjectMapper.Map<List<ISPServicesPro.FundingMethods.FundingMethod>, List<LookupDto<Guid>>>(lookupData)
            };
        }

        public virtual async Task<PagedResultDto<LookupDto<Guid>>> GetPersonLookupAsync(LookupRequestDto input)
        {
            var query = (await _personRepository.GetQueryableAsync())
                .WhereIf(!string.IsNullOrWhiteSpace(input.Filter),
                    x => x.FullNameArabic != null &&
                         x.FullNameArabic.Contains(input.Filter));

            var lookupData = await query.PageBy(input.SkipCount, input.MaxResultCount).ToDynamicListAsync<ISPServicesPro.People.Person>();
            var totalCount = query.Count();
            return new PagedResultDto<LookupDto<Guid>>
            {
                TotalCount = totalCount,
                Items = ObjectMapper.Map<List<ISPServicesPro.People.Person>, List<LookupDto<Guid>>>(lookupData)
            };
        }

        [Authorize(ISPServicesProPermissions.MoneyTransactions.Delete)]
        public virtual async Task DeleteAsync(Guid id)
        {
            await _moneyTransactionRepository.DeleteAsync(id);
        }

        [Authorize(ISPServicesProPermissions.MoneyTransactions.Create)]
        public virtual async Task<MoneyTransactionDto> CreateAsync(MoneyTransactionCreateDto input)
        {
            if (input.FundingMethodId == default)
            {
                throw new UserFriendlyException(L["The {0} field is required.", L["FundingMethod"]]);
            }
            if (input.PersonId == default)
            {
                throw new UserFriendlyException(L["The {0} field is required.", L["Person"]]);
            }

            var moneyTransaction = await _moneyTransactionManager.CreateAsync(
            input.FundingMethodId, input.PersonId, input.Value, input.CreditBefore, input.CreditAfter, input.SmsStatus, input.Notes, input.Msg
            );

            return ObjectMapper.Map<MoneyTransaction, MoneyTransactionDto>(moneyTransaction);
        }

        [Authorize(ISPServicesProPermissions.MoneyTransactions.Edit)]
        public virtual async Task<MoneyTransactionDto> UpdateAsync(Guid id, MoneyTransactionUpdateDto input)
        {
            if (input.FundingMethodId == default)
            {
                throw new UserFriendlyException(L["The {0} field is required.", L["FundingMethod"]]);
            }
            if (input.PersonId == default)
            {
                throw new UserFriendlyException(L["The {0} field is required.", L["Person"]]);
            }

            var moneyTransaction = await _moneyTransactionManager.UpdateAsync(
            id,
            input.FundingMethodId, input.PersonId, input.Value, input.CreditBefore, input.CreditAfter, input.SmsStatus, input.Notes, input.Msg, input.ConcurrencyStamp
            );

            return ObjectMapper.Map<MoneyTransaction, MoneyTransactionDto>(moneyTransaction);
        }

        [AllowAnonymous]
        public virtual async Task<IRemoteStreamContent> GetListAsExcelFileAsync(MoneyTransactionExcelDownloadDto input)
        {
            var downloadToken = await _downloadTokenCache.GetAsync(input.DownloadToken);
            if (downloadToken == null || input.DownloadToken != downloadToken.Token)
            {
                throw new AbpAuthorizationException("Invalid download token: " + input.DownloadToken);
            }

            var moneyTransactions = await _moneyTransactionRepository.GetListWithNavigationPropertiesAsync(input.FilterText, input.ValueMin, input.ValueMax, input.CreditBeforeMin, input.CreditBeforeMax, input.CreditAfterMin, input.CreditAfterMax, input.Notes, input.SmsStatus, input.Msg, input.FundingMethodId, input.PersonId);
            var items = moneyTransactions.Select(item => new
            {
                Value = item.MoneyTransaction.Value,
                CreditBefore = item.MoneyTransaction.CreditBefore,
                CreditAfter = item.MoneyTransaction.CreditAfter,
                Notes = item.MoneyTransaction.Notes,
                SmsStatus = item.MoneyTransaction.SmsStatus,
                Msg = item.MoneyTransaction.Msg,

                FundingMethod = item.FundingMethod?.Title,
                Person = item.Person?.FullNameArabic,

            });

            var memoryStream = new MemoryStream();
            await memoryStream.SaveAsAsync(items);
            memoryStream.Seek(0, SeekOrigin.Begin);

            return new RemoteStreamContent(memoryStream, "MoneyTransactions.xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
        }

        [Authorize(ISPServicesProPermissions.MoneyTransactions.Delete)]
        public virtual async Task DeleteByIdsAsync(List<Guid> moneytransactionIds)
        {
            await _moneyTransactionRepository.DeleteManyAsync(moneytransactionIds);
        }

        [Authorize(ISPServicesProPermissions.MoneyTransactions.Delete)]
        public virtual async Task DeleteAllAsync(GetMoneyTransactionsInput input)
        {
            await _moneyTransactionRepository.DeleteAllAsync(input.FilterText, input.ValueMin, input.ValueMax, input.CreditBeforeMin, input.CreditBeforeMax, input.CreditAfterMin, input.CreditAfterMax, input.Notes, input.SmsStatus, input.Msg, input.FundingMethodId, input.PersonId);
        }
        public virtual async Task<ISPServicesPro.Shared.DownloadTokenResultDto> GetDownloadTokenAsync()
        {
            var token = Guid.NewGuid().ToString("N");

            await _downloadTokenCache.SetAsync(
                token,
                new MoneyTransactionDownloadTokenCacheItem { Token = token },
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