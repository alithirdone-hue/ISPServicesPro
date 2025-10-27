using ISPServicesPro.MoneyTransactions;
using ISPServicesPro.People;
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

namespace ISPServicesPro.InvoicePayments
{
    public abstract class EfCoreInvoicePaymentRepositoryBase : EfCoreRepository<ISPServicesProDbContext, InvoicePayment, Guid>
    {
        public EfCoreInvoicePaymentRepositoryBase(IDbContextProvider<ISPServicesProDbContext> dbContextProvider)
            : base(dbContextProvider)
        {

        }

        public virtual async Task DeleteAllAsync(
            string? filterText = null,
                        string? phoneNumberPaidFor = null,
            string? subscriberMobile = null,
            double? valueMin = null,
            double? valueMax = null,
            string? notes = null,
            Guid? personId = null,
            Guid? moneyTransactionId = null,
            CancellationToken cancellationToken = default)
        {
            var query = await GetQueryForNavigationPropertiesAsync();

            query = ApplyFilter(query, filterText, phoneNumberPaidFor, subscriberMobile, valueMin, valueMax, notes, personId, moneyTransactionId);

            var ids = query.Select(x => x.InvoicePayment.Id);
            await DeleteManyAsync(ids, cancellationToken: GetCancellationToken(cancellationToken));
        }

        public virtual async Task<InvoicePaymentWithNavigationProperties> GetWithNavigationPropertiesAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var dbContext = await GetDbContextAsync();

            return (await GetDbSetAsync()).Where(b => b.Id == id)
                .Select(invoicePayment => new InvoicePaymentWithNavigationProperties
                {
                    InvoicePayment = invoicePayment,
                    Person = dbContext.Set<Person>().FirstOrDefault(c => c.Id == invoicePayment.PersonId),
                    MoneyTransaction = dbContext.Set<MoneyTransaction>().FirstOrDefault(c => c.Id == invoicePayment.MoneyTransactionId)
                }).FirstOrDefault();
        }

        public virtual async Task<List<InvoicePaymentWithNavigationProperties>> GetListWithNavigationPropertiesAsync(
            string? filterText = null,
            string? phoneNumberPaidFor = null,
            string? subscriberMobile = null,
            double? valueMin = null,
            double? valueMax = null,
            string? notes = null,
            Guid? personId = null,
            Guid? moneyTransactionId = null,
            string? sorting = null,
            int maxResultCount = int.MaxValue,
            int skipCount = 0,
            CancellationToken cancellationToken = default)
        {
            var query = await GetQueryForNavigationPropertiesAsync();
            query = ApplyFilter(query, filterText, phoneNumberPaidFor, subscriberMobile, valueMin, valueMax, notes, personId, moneyTransactionId);
            query = query.OrderBy(string.IsNullOrWhiteSpace(sorting) ? InvoicePaymentConsts.GetDefaultSorting(true) : sorting);
            return await query.PageBy(skipCount, maxResultCount).ToListAsync(cancellationToken);
        }

        protected virtual async Task<IQueryable<InvoicePaymentWithNavigationProperties>> GetQueryForNavigationPropertiesAsync()
        {
            return from invoicePayment in (await GetDbSetAsync())
                   join person in (await GetDbContextAsync()).Set<Person>() on invoicePayment.PersonId equals person.Id into people
                   from person in people.DefaultIfEmpty()
                   join moneyTransaction in (await GetDbContextAsync()).Set<MoneyTransaction>() on invoicePayment.MoneyTransactionId equals moneyTransaction.Id into moneyTransactions
                   from moneyTransaction in moneyTransactions.DefaultIfEmpty()
                   select new InvoicePaymentWithNavigationProperties
                   {
                       InvoicePayment = invoicePayment,
                       Person = person,
                       MoneyTransaction = moneyTransaction
                   };
        }

        protected virtual IQueryable<InvoicePaymentWithNavigationProperties> ApplyFilter(
            IQueryable<InvoicePaymentWithNavigationProperties> query,
            string? filterText,
            string? phoneNumberPaidFor = null,
            string? subscriberMobile = null,
            double? valueMin = null,
            double? valueMax = null,
            string? notes = null,
            Guid? personId = null,
            Guid? moneyTransactionId = null)
        {
            return query
                .WhereIf(!string.IsNullOrWhiteSpace(filterText), e => e.InvoicePayment.PhoneNumberPaidFor!.Contains(filterText!) || e.InvoicePayment.SubscriberMobile!.Contains(filterText!) || e.InvoicePayment.Notes!.Contains(filterText!))
                    .WhereIf(!string.IsNullOrWhiteSpace(phoneNumberPaidFor), e => e.InvoicePayment.PhoneNumberPaidFor.Contains(phoneNumberPaidFor))
                    .WhereIf(!string.IsNullOrWhiteSpace(subscriberMobile), e => e.InvoicePayment.SubscriberMobile.Contains(subscriberMobile))
                    .WhereIf(valueMin.HasValue, e => e.InvoicePayment.Value >= valueMin!.Value)
                    .WhereIf(valueMax.HasValue, e => e.InvoicePayment.Value <= valueMax!.Value)
                    .WhereIf(!string.IsNullOrWhiteSpace(notes), e => e.InvoicePayment.Notes.Contains(notes))
                    .WhereIf(personId != null && personId != Guid.Empty, e => e.Person != null && e.Person.Id == personId)
                    .WhereIf(moneyTransactionId != null && moneyTransactionId != Guid.Empty, e => e.MoneyTransaction != null && e.MoneyTransaction.Id == moneyTransactionId);
        }

        public virtual async Task<List<InvoicePayment>> GetListAsync(
            string? filterText = null,
            string? phoneNumberPaidFor = null,
            string? subscriberMobile = null,
            double? valueMin = null,
            double? valueMax = null,
            string? notes = null,
            string? sorting = null,
            int maxResultCount = int.MaxValue,
            int skipCount = 0,
            CancellationToken cancellationToken = default)
        {
            var query = ApplyFilter((await GetQueryableAsync()), filterText, phoneNumberPaidFor, subscriberMobile, valueMin, valueMax, notes);
            query = query.OrderBy(string.IsNullOrWhiteSpace(sorting) ? InvoicePaymentConsts.GetDefaultSorting(false) : sorting);
            return await query.PageBy(skipCount, maxResultCount).ToListAsync(cancellationToken);
        }

        public virtual async Task<long> GetCountAsync(
            string? filterText = null,
            string? phoneNumberPaidFor = null,
            string? subscriberMobile = null,
            double? valueMin = null,
            double? valueMax = null,
            string? notes = null,
            Guid? personId = null,
            Guid? moneyTransactionId = null,
            CancellationToken cancellationToken = default)
        {
            var query = await GetQueryForNavigationPropertiesAsync();
            query = ApplyFilter(query, filterText, phoneNumberPaidFor, subscriberMobile, valueMin, valueMax, notes, personId, moneyTransactionId);
            return await query.LongCountAsync(GetCancellationToken(cancellationToken));
        }

        protected virtual IQueryable<InvoicePayment> ApplyFilter(
            IQueryable<InvoicePayment> query,
            string? filterText = null,
            string? phoneNumberPaidFor = null,
            string? subscriberMobile = null,
            double? valueMin = null,
            double? valueMax = null,
            string? notes = null)
        {
            return query
                    .WhereIf(!string.IsNullOrWhiteSpace(filterText), e => e.PhoneNumberPaidFor!.Contains(filterText!) || e.SubscriberMobile!.Contains(filterText!) || e.Notes!.Contains(filterText!))
                    .WhereIf(!string.IsNullOrWhiteSpace(phoneNumberPaidFor), e => e.PhoneNumberPaidFor.Contains(phoneNumberPaidFor))
                    .WhereIf(!string.IsNullOrWhiteSpace(subscriberMobile), e => e.SubscriberMobile.Contains(subscriberMobile))
                    .WhereIf(valueMin.HasValue, e => e.Value >= valueMin!.Value)
                    .WhereIf(valueMax.HasValue, e => e.Value <= valueMax!.Value)
                    .WhereIf(!string.IsNullOrWhiteSpace(notes), e => e.Notes.Contains(notes));
        }
    }
}