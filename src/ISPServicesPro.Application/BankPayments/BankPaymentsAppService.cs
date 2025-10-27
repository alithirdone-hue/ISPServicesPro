using ISPServicesPro.Shared;
using ISPServicesPro.People;
using ISPServicesPro.BankBranches;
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
using ISPServicesPro.BankPayments;
using MiniExcelLibs;
using Volo.Abp.Content;
using Volo.Abp.Authorization;
using Volo.Abp.Caching;
using Microsoft.Extensions.Caching.Distributed;
using ISPServicesPro.Shared;

namespace ISPServicesPro.BankPayments
{

    [Authorize(ISPServicesProPermissions.BankPayments.Default)]
    public abstract class BankPaymentsAppServiceBase : ISPServicesProAppService
    {
        protected IDistributedCache<BankPaymentDownloadTokenCacheItem, string> _downloadTokenCache;
        protected IBankPaymentRepository _bankPaymentRepository;
        protected BankPaymentManager _bankPaymentManager;

        protected IRepository<ISPServicesPro.BankBranches.BankBranch, Guid> _bankBranchRepository;
        protected IRepository<ISPServicesPro.People.Person, Guid> _personRepository;

        public BankPaymentsAppServiceBase(IBankPaymentRepository bankPaymentRepository, BankPaymentManager bankPaymentManager, IDistributedCache<BankPaymentDownloadTokenCacheItem, string> downloadTokenCache, IRepository<ISPServicesPro.BankBranches.BankBranch, Guid> bankBranchRepository, IRepository<ISPServicesPro.People.Person, Guid> personRepository)
        {
            _downloadTokenCache = downloadTokenCache;
            _bankPaymentRepository = bankPaymentRepository;
            _bankPaymentManager = bankPaymentManager; _bankBranchRepository = bankBranchRepository;
            _personRepository = personRepository;

        }

        public virtual async Task<PagedResultDto<BankPaymentWithNavigationPropertiesDto>> GetListAsync(GetBankPaymentsInput input)
        {
            var totalCount = await _bankPaymentRepository.GetCountAsync(input.FilterText, input.SubscriberMobile, input.PaymentValueMin, input.PaymentValueMax, input.PaymentDateMin, input.PaymentDateMax, input.Notes, input.Address, input.NotificationNumber, input.BankBranchId, input.PersonId);
            var items = await _bankPaymentRepository.GetListWithNavigationPropertiesAsync(input.FilterText, input.SubscriberMobile, input.PaymentValueMin, input.PaymentValueMax, input.PaymentDateMin, input.PaymentDateMax, input.Notes, input.Address, input.NotificationNumber, input.BankBranchId, input.PersonId, input.Sorting, input.MaxResultCount, input.SkipCount);

            return new PagedResultDto<BankPaymentWithNavigationPropertiesDto>
            {
                TotalCount = totalCount,
                Items = ObjectMapper.Map<List<BankPaymentWithNavigationProperties>, List<BankPaymentWithNavigationPropertiesDto>>(items)
            };
        }

        public virtual async Task<BankPaymentWithNavigationPropertiesDto> GetWithNavigationPropertiesAsync(Guid id)
        {
            return ObjectMapper.Map<BankPaymentWithNavigationProperties, BankPaymentWithNavigationPropertiesDto>
                (await _bankPaymentRepository.GetWithNavigationPropertiesAsync(id));
        }

        public virtual async Task<BankPaymentDto> GetAsync(Guid id)
        {
            return ObjectMapper.Map<BankPayment, BankPaymentDto>(await _bankPaymentRepository.GetAsync(id));
        }

        public virtual async Task<PagedResultDto<LookupDto<Guid>>> GetBankBranchLookupAsync(LookupRequestDto input)
        {
            var query = (await _bankBranchRepository.GetQueryableAsync())
                .WhereIf(!string.IsNullOrWhiteSpace(input.Filter),
                    x => x.Name != null &&
                         x.Name.Contains(input.Filter));

            var lookupData = await query.PageBy(input.SkipCount, input.MaxResultCount).ToDynamicListAsync<ISPServicesPro.BankBranches.BankBranch>();
            var totalCount = query.Count();
            return new PagedResultDto<LookupDto<Guid>>
            {
                TotalCount = totalCount,
                Items = ObjectMapper.Map<List<ISPServicesPro.BankBranches.BankBranch>, List<LookupDto<Guid>>>(lookupData)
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

        [Authorize(ISPServicesProPermissions.BankPayments.Delete)]
        public virtual async Task DeleteAsync(Guid id)
        {
            await _bankPaymentRepository.DeleteAsync(id);
        }

        [Authorize(ISPServicesProPermissions.BankPayments.Create)]
        public virtual async Task<BankPaymentDto> CreateAsync(BankPaymentCreateDto input)
        {
            if (input.BankBranchId == default)
            {
                throw new UserFriendlyException(L["The {0} field is required.", L["BankBranch"]]);
            }
            if (input.PersonId == default)
            {
                throw new UserFriendlyException(L["The {0} field is required.", L["Person"]]);
            }

            var bankPayment = await _bankPaymentManager.CreateAsync(
            input.BankBranchId, input.PersonId, input.PaymentValue, input.PaymentDate, input.SubscriberMobile, input.Notes, input.Address, input.NotificationNumber
            );

            return ObjectMapper.Map<BankPayment, BankPaymentDto>(bankPayment);
        }

        [Authorize(ISPServicesProPermissions.BankPayments.Edit)]
        public virtual async Task<BankPaymentDto> UpdateAsync(Guid id, BankPaymentUpdateDto input)
        {
            if (input.BankBranchId == default)
            {
                throw new UserFriendlyException(L["The {0} field is required.", L["BankBranch"]]);
            }
            if (input.PersonId == default)
            {
                throw new UserFriendlyException(L["The {0} field is required.", L["Person"]]);
            }

            var bankPayment = await _bankPaymentManager.UpdateAsync(
            id,
            input.BankBranchId, input.PersonId, input.PaymentValue, input.PaymentDate, input.SubscriberMobile, input.Notes, input.Address, input.NotificationNumber, input.ConcurrencyStamp
            );

            return ObjectMapper.Map<BankPayment, BankPaymentDto>(bankPayment);
        }

        [AllowAnonymous]
        public virtual async Task<IRemoteStreamContent> GetListAsExcelFileAsync(BankPaymentExcelDownloadDto input)
        {
            var downloadToken = await _downloadTokenCache.GetAsync(input.DownloadToken);
            if (downloadToken == null || input.DownloadToken != downloadToken.Token)
            {
                throw new AbpAuthorizationException("Invalid download token: " + input.DownloadToken);
            }

            var bankPayments = await _bankPaymentRepository.GetListWithNavigationPropertiesAsync(input.FilterText, input.SubscriberMobile, input.PaymentValueMin, input.PaymentValueMax, input.PaymentDateMin, input.PaymentDateMax, input.Notes, input.Address, input.NotificationNumber, input.BankBranchId, input.PersonId);
            var items = bankPayments.Select(item => new
            {
                SubscriberMobile = item.BankPayment.SubscriberMobile,
                PaymentValue = item.BankPayment.PaymentValue,
                PaymentDate = item.BankPayment.PaymentDate,
                Notes = item.BankPayment.Notes,
                Address = item.BankPayment.Address,
                NotificationNumber = item.BankPayment.NotificationNumber,

                BankBranch = item.BankBranch?.Name,
                Person = item.Person?.FullNameArabic,

            });

            var memoryStream = new MemoryStream();
            await memoryStream.SaveAsAsync(items);
            memoryStream.Seek(0, SeekOrigin.Begin);

            return new RemoteStreamContent(memoryStream, "BankPayments.xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
        }

        [Authorize(ISPServicesProPermissions.BankPayments.Delete)]
        public virtual async Task DeleteByIdsAsync(List<Guid> bankpaymentIds)
        {
            await _bankPaymentRepository.DeleteManyAsync(bankpaymentIds);
        }

        [Authorize(ISPServicesProPermissions.BankPayments.Delete)]
        public virtual async Task DeleteAllAsync(GetBankPaymentsInput input)
        {
            await _bankPaymentRepository.DeleteAllAsync(input.FilterText, input.SubscriberMobile, input.PaymentValueMin, input.PaymentValueMax, input.PaymentDateMin, input.PaymentDateMax, input.Notes, input.Address, input.NotificationNumber, input.BankBranchId, input.PersonId);
        }
        public virtual async Task<ISPServicesPro.Shared.DownloadTokenResultDto> GetDownloadTokenAsync()
        {
            var token = Guid.NewGuid().ToString("N");

            await _downloadTokenCache.SetAsync(
                token,
                new BankPaymentDownloadTokenCacheItem { Token = token },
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