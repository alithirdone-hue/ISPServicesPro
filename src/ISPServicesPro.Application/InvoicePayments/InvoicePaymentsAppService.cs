using ISPServicesPro.Shared;
using ISPServicesPro.MoneyTransactions;
using ISPServicesPro.People;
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
using ISPServicesPro.InvoicePayments;
using MiniExcelLibs;
using Volo.Abp.Content;
using Volo.Abp.Authorization;
using Volo.Abp.Caching;
using Microsoft.Extensions.Caching.Distributed;
using ISPServicesPro.Shared;

namespace ISPServicesPro.InvoicePayments
{

    [Authorize(ISPServicesProPermissions.InvoicePayments.Default)]
    public abstract class InvoicePaymentsAppServiceBase : ISPServicesProAppService
    {
        protected IDistributedCache<InvoicePaymentDownloadTokenCacheItem, string> _downloadTokenCache;
        protected IInvoicePaymentRepository _invoicePaymentRepository;
        protected InvoicePaymentManager _invoicePaymentManager;

        protected IRepository<ISPServicesPro.People.Person, Guid> _personRepository;
        protected IRepository<ISPServicesPro.MoneyTransactions.MoneyTransaction, Guid> _moneyTransactionRepository;

        public InvoicePaymentsAppServiceBase(IInvoicePaymentRepository invoicePaymentRepository, InvoicePaymentManager invoicePaymentManager, IDistributedCache<InvoicePaymentDownloadTokenCacheItem, string> downloadTokenCache, IRepository<ISPServicesPro.People.Person, Guid> personRepository, IRepository<ISPServicesPro.MoneyTransactions.MoneyTransaction, Guid> moneyTransactionRepository)
        {
            _downloadTokenCache = downloadTokenCache;
            _invoicePaymentRepository = invoicePaymentRepository;
            _invoicePaymentManager = invoicePaymentManager; _personRepository = personRepository;
            _moneyTransactionRepository = moneyTransactionRepository;

        }

        public virtual async Task<PagedResultDto<InvoicePaymentWithNavigationPropertiesDto>> GetListAsync(GetInvoicePaymentsInput input)
        {
            var totalCount = await _invoicePaymentRepository.GetCountAsync(input.FilterText, input.PhoneNumberPaidFor, input.SubscriberMobile, input.ValueMin, input.ValueMax, input.Notes, input.PersonId, input.MoneyTransactionId);
            var items = await _invoicePaymentRepository.GetListWithNavigationPropertiesAsync(input.FilterText, input.PhoneNumberPaidFor, input.SubscriberMobile, input.ValueMin, input.ValueMax, input.Notes, input.PersonId, input.MoneyTransactionId, input.Sorting, input.MaxResultCount, input.SkipCount);

            return new PagedResultDto<InvoicePaymentWithNavigationPropertiesDto>
            {
                TotalCount = totalCount,
                Items = ObjectMapper.Map<List<InvoicePaymentWithNavigationProperties>, List<InvoicePaymentWithNavigationPropertiesDto>>(items)
            };
        }

        public virtual async Task<InvoicePaymentWithNavigationPropertiesDto> GetWithNavigationPropertiesAsync(Guid id)
        {
            return ObjectMapper.Map<InvoicePaymentWithNavigationProperties, InvoicePaymentWithNavigationPropertiesDto>
                (await _invoicePaymentRepository.GetWithNavigationPropertiesAsync(id));
        }

        public virtual async Task<InvoicePaymentDto> GetAsync(Guid id)
        {
            return ObjectMapper.Map<InvoicePayment, InvoicePaymentDto>(await _invoicePaymentRepository.GetAsync(id));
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

        public virtual async Task<PagedResultDto<LookupDto<Guid>>> GetMoneyTransactionLookupAsync(LookupRequestDto input)
        {
            var query = (await _moneyTransactionRepository.GetQueryableAsync())
                .WhereIf(!string.IsNullOrWhiteSpace(input.Filter),
                    x => x.Notes != null &&
                         x.Notes.Contains(input.Filter));

            var lookupData = await query.PageBy(input.SkipCount, input.MaxResultCount).ToDynamicListAsync<ISPServicesPro.MoneyTransactions.MoneyTransaction>();
            var totalCount = query.Count();
            return new PagedResultDto<LookupDto<Guid>>
            {
                TotalCount = totalCount,
                Items = ObjectMapper.Map<List<ISPServicesPro.MoneyTransactions.MoneyTransaction>, List<LookupDto<Guid>>>(lookupData)
            };
        }

        [Authorize(ISPServicesProPermissions.InvoicePayments.Delete)]
        public virtual async Task DeleteAsync(Guid id)
        {
            await _invoicePaymentRepository.DeleteAsync(id);
        }

        [Authorize(ISPServicesProPermissions.InvoicePayments.Create)]
        public virtual async Task<InvoicePaymentDto> CreateAsync(InvoicePaymentCreateDto input)
        {
            if (input.PersonId == default)
            {
                throw new UserFriendlyException(L["The {0} field is required.", L["Person"]]);
            }
            if (input.MoneyTransactionId == default)
            {
                throw new UserFriendlyException(L["The {0} field is required.", L["MoneyTransaction"]]);
            }

            var invoicePayment = await _invoicePaymentManager.CreateAsync(
            input.PersonId, input.MoneyTransactionId, input.PhoneNumberPaidFor, input.Value, input.SubscriberMobile, input.Notes
            );

            return ObjectMapper.Map<InvoicePayment, InvoicePaymentDto>(invoicePayment);
        }

        [Authorize(ISPServicesProPermissions.InvoicePayments.Edit)]
        public virtual async Task<InvoicePaymentDto> UpdateAsync(Guid id, InvoicePaymentUpdateDto input)
        {
            if (input.PersonId == default)
            {
                throw new UserFriendlyException(L["The {0} field is required.", L["Person"]]);
            }
            if (input.MoneyTransactionId == default)
            {
                throw new UserFriendlyException(L["The {0} field is required.", L["MoneyTransaction"]]);
            }

            var invoicePayment = await _invoicePaymentManager.UpdateAsync(
            id,
            input.PersonId, input.MoneyTransactionId, input.PhoneNumberPaidFor, input.Value, input.SubscriberMobile, input.Notes, input.ConcurrencyStamp
            );

            return ObjectMapper.Map<InvoicePayment, InvoicePaymentDto>(invoicePayment);
        }

        [AllowAnonymous]
        public virtual async Task<IRemoteStreamContent> GetListAsExcelFileAsync(InvoicePaymentExcelDownloadDto input)
        {
            var downloadToken = await _downloadTokenCache.GetAsync(input.DownloadToken);
            if (downloadToken == null || input.DownloadToken != downloadToken.Token)
            {
                throw new AbpAuthorizationException("Invalid download token: " + input.DownloadToken);
            }

            var invoicePayments = await _invoicePaymentRepository.GetListWithNavigationPropertiesAsync(input.FilterText, input.PhoneNumberPaidFor, input.SubscriberMobile, input.ValueMin, input.ValueMax, input.Notes, input.PersonId, input.MoneyTransactionId);
            var items = invoicePayments.Select(item => new
            {
                PhoneNumberPaidFor = item.InvoicePayment.PhoneNumberPaidFor,
                SubscriberMobile = item.InvoicePayment.SubscriberMobile,
                Value = item.InvoicePayment.Value,
                Notes = item.InvoicePayment.Notes,

                Person = item.Person?.FullNameArabic,
                MoneyTransaction = item.MoneyTransaction?.Notes,

            });

            var memoryStream = new MemoryStream();
            await memoryStream.SaveAsAsync(items);
            memoryStream.Seek(0, SeekOrigin.Begin);

            return new RemoteStreamContent(memoryStream, "InvoicePayments.xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
        }

        [Authorize(ISPServicesProPermissions.InvoicePayments.Delete)]
        public virtual async Task DeleteByIdsAsync(List<Guid> invoicepaymentIds)
        {
            await _invoicePaymentRepository.DeleteManyAsync(invoicepaymentIds);
        }

        [Authorize(ISPServicesProPermissions.InvoicePayments.Delete)]
        public virtual async Task DeleteAllAsync(GetInvoicePaymentsInput input)
        {
            await _invoicePaymentRepository.DeleteAllAsync(input.FilterText, input.PhoneNumberPaidFor, input.SubscriberMobile, input.ValueMin, input.ValueMax, input.Notes, input.PersonId, input.MoneyTransactionId);
        }
        public virtual async Task<ISPServicesPro.Shared.DownloadTokenResultDto> GetDownloadTokenAsync()
        {
            var token = Guid.NewGuid().ToString("N");

            await _downloadTokenCache.SetAsync(
                token,
                new InvoicePaymentDownloadTokenCacheItem { Token = token },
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