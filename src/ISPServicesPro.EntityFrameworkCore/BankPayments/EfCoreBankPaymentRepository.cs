using ISPServicesPro.People;
using ISPServicesPro.BankBranches;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;
using ISPServicesPro.EntityFrameworkCore;

namespace ISPServicesPro.BankPayments
{
    public abstract class EfCoreBankPaymentRepositoryBase : EfCoreRepository<ISPServicesProDbContext, BankPayment, Guid>
    {
        public EfCoreBankPaymentRepositoryBase(IDbContextProvider<ISPServicesProDbContext> dbContextProvider)
            : base(dbContextProvider)
        {

        }

        public virtual async Task DeleteAllAsync(
            string? filterText = null,
                        string? subscriberMobile = null,
            double? paymentValueMin = null,
            double? paymentValueMax = null,
            DateTime? paymentDateMin = null,
            DateTime? paymentDateMax = null,
            string? notes = null,
            string? address = null,
            string? notificationNumber = null,
            Guid? bankBranchId = null,
            Guid? personId = null,
            CancellationToken cancellationToken = default)
        {
            var query = await GetQueryForNavigationPropertiesAsync();

            query = ApplyFilter(query, filterText, subscriberMobile, paymentValueMin, paymentValueMax, paymentDateMin, paymentDateMax, notes, address, notificationNumber, bankBranchId, personId);

            var ids = query.Select(x => x.BankPayment.Id);
            await DeleteManyAsync(ids, cancellationToken: GetCancellationToken(cancellationToken));
        }

        public virtual async Task<BankPaymentWithNavigationProperties> GetWithNavigationPropertiesAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var dbContext = await GetDbContextAsync();

            return (await GetDbSetAsync()).Where(b => b.Id == id)
                .Select(bankPayment => new BankPaymentWithNavigationProperties
                {
                    BankPayment = bankPayment,
                    BankBranch = dbContext.Set<BankBranch>().FirstOrDefault(c => c.Id == bankPayment.BankBranchId),
                    Person = dbContext.Set<Person>().FirstOrDefault(c => c.Id == bankPayment.PersonId)
                }).FirstOrDefault();
        }

        public virtual async Task<List<BankPaymentWithNavigationProperties>> GetListWithNavigationPropertiesAsync(
            string? filterText = null,
            string? subscriberMobile = null,
            double? paymentValueMin = null,
            double? paymentValueMax = null,
            DateTime? paymentDateMin = null,
            DateTime? paymentDateMax = null,
            string? notes = null,
            string? address = null,
            string? notificationNumber = null,
            Guid? bankBranchId = null,
            Guid? personId = null,
            string? sorting = null,
            int maxResultCount = int.MaxValue,
            int skipCount = 0,
            CancellationToken cancellationToken = default)
        {
            var query = await GetQueryForNavigationPropertiesAsync();
            query = ApplyFilter(query, filterText, subscriberMobile, paymentValueMin, paymentValueMax, paymentDateMin, paymentDateMax, notes, address, notificationNumber, bankBranchId, personId);
            query = query.OrderBy(string.IsNullOrWhiteSpace(sorting) ? BankPaymentConsts.GetDefaultSorting(true) : sorting);
            return await query.PageBy(skipCount, maxResultCount).ToListAsync(cancellationToken);
        }

        protected virtual async Task<IQueryable<BankPaymentWithNavigationProperties>> GetQueryForNavigationPropertiesAsync()
        {
            return from bankPayment in (await GetDbSetAsync())
                   join bankBranch in (await GetDbContextAsync()).Set<BankBranch>() on bankPayment.BankBranchId equals bankBranch.Id into bankBranches
                   from bankBranch in bankBranches.DefaultIfEmpty()
                   join person in (await GetDbContextAsync()).Set<Person>() on bankPayment.PersonId equals person.Id into people
                   from person in people.DefaultIfEmpty()
                   select new BankPaymentWithNavigationProperties
                   {
                       BankPayment = bankPayment,
                       BankBranch = bankBranch,
                       Person = person
                   };
        }

        protected virtual IQueryable<BankPaymentWithNavigationProperties> ApplyFilter(
            IQueryable<BankPaymentWithNavigationProperties> query,
            string? filterText,
            string? subscriberMobile = null,
            double? paymentValueMin = null,
            double? paymentValueMax = null,
            DateTime? paymentDateMin = null,
            DateTime? paymentDateMax = null,
            string? notes = null,
            string? address = null,
            string? notificationNumber = null,
            Guid? bankBranchId = null,
            Guid? personId = null)
        {
            return query
                .WhereIf(!string.IsNullOrWhiteSpace(filterText), e => e.BankPayment.SubscriberMobile!.Contains(filterText!) || e.BankPayment.Notes!.Contains(filterText!) || e.BankPayment.Address!.Contains(filterText!) || e.BankPayment.NotificationNumber!.Contains(filterText!))
                    .WhereIf(!string.IsNullOrWhiteSpace(subscriberMobile), e => e.BankPayment.SubscriberMobile.Contains(subscriberMobile))
                    .WhereIf(paymentValueMin.HasValue, e => e.BankPayment.PaymentValue >= paymentValueMin!.Value)
                    .WhereIf(paymentValueMax.HasValue, e => e.BankPayment.PaymentValue <= paymentValueMax!.Value)
                    .WhereIf(paymentDateMin.HasValue, e => e.BankPayment.PaymentDate >= paymentDateMin!.Value)
                    .WhereIf(paymentDateMax.HasValue, e => e.BankPayment.PaymentDate <= paymentDateMax!.Value)
                    .WhereIf(!string.IsNullOrWhiteSpace(notes), e => e.BankPayment.Notes.Contains(notes))
                    .WhereIf(!string.IsNullOrWhiteSpace(address), e => e.BankPayment.Address.Contains(address))
                    .WhereIf(!string.IsNullOrWhiteSpace(notificationNumber), e => e.BankPayment.NotificationNumber.Contains(notificationNumber))
                    .WhereIf(bankBranchId != null && bankBranchId != Guid.Empty, e => e.BankBranch != null && e.BankBranch.Id == bankBranchId)
                    .WhereIf(personId != null && personId != Guid.Empty, e => e.Person != null && e.Person.Id == personId);
        }

        public virtual async Task<List<BankPayment>> GetListAsync(
            string? filterText = null,
            string? subscriberMobile = null,
            double? paymentValueMin = null,
            double? paymentValueMax = null,
            DateTime? paymentDateMin = null,
            DateTime? paymentDateMax = null,
            string? notes = null,
            string? address = null,
            string? notificationNumber = null,
            string? sorting = null,
            int maxResultCount = int.MaxValue,
            int skipCount = 0,
            CancellationToken cancellationToken = default)
        {
            var query = ApplyFilter((await GetQueryableAsync()), filterText, subscriberMobile, paymentValueMin, paymentValueMax, paymentDateMin, paymentDateMax, notes, address, notificationNumber);
            query = query.OrderBy(string.IsNullOrWhiteSpace(sorting) ? BankPaymentConsts.GetDefaultSorting(false) : sorting);
            return await query.PageBy(skipCount, maxResultCount).ToListAsync(cancellationToken);
        }

        public virtual async Task<long> GetCountAsync(
            string? filterText = null,
            string? subscriberMobile = null,
            double? paymentValueMin = null,
            double? paymentValueMax = null,
            DateTime? paymentDateMin = null,
            DateTime? paymentDateMax = null,
            string? notes = null,
            string? address = null,
            string? notificationNumber = null,
            Guid? bankBranchId = null,
            Guid? personId = null,
            CancellationToken cancellationToken = default)
        {
            var query = await GetQueryForNavigationPropertiesAsync();
            query = ApplyFilter(query, filterText, subscriberMobile, paymentValueMin, paymentValueMax, paymentDateMin, paymentDateMax, notes, address, notificationNumber, bankBranchId, personId);
            return await query.LongCountAsync(GetCancellationToken(cancellationToken));
        }

        protected virtual IQueryable<BankPayment> ApplyFilter(
            IQueryable<BankPayment> query,
            string? filterText = null,
            string? subscriberMobile = null,
            double? paymentValueMin = null,
            double? paymentValueMax = null,
            DateTime? paymentDateMin = null,
            DateTime? paymentDateMax = null,
            string? notes = null,
            string? address = null,
            string? notificationNumber = null)
        {
            return query
                    .WhereIf(!string.IsNullOrWhiteSpace(filterText), e => e.SubscriberMobile!.Contains(filterText!) || e.Notes!.Contains(filterText!) || e.Address!.Contains(filterText!) || e.NotificationNumber!.Contains(filterText!))
                    .WhereIf(!string.IsNullOrWhiteSpace(subscriberMobile), e => e.SubscriberMobile.Contains(subscriberMobile))
                    .WhereIf(paymentValueMin.HasValue, e => e.PaymentValue >= paymentValueMin!.Value)
                    .WhereIf(paymentValueMax.HasValue, e => e.PaymentValue <= paymentValueMax!.Value)
                    .WhereIf(paymentDateMin.HasValue, e => e.PaymentDate >= paymentDateMin!.Value)
                    .WhereIf(paymentDateMax.HasValue, e => e.PaymentDate <= paymentDateMax!.Value)
                    .WhereIf(!string.IsNullOrWhiteSpace(notes), e => e.Notes.Contains(notes))
                    .WhereIf(!string.IsNullOrWhiteSpace(address), e => e.Address.Contains(address))
                    .WhereIf(!string.IsNullOrWhiteSpace(notificationNumber), e => e.NotificationNumber.Contains(notificationNumber));
        }
    }
}