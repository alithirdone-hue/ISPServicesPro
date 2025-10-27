using ISPServicesPro.People;
using ISPServicesPro.FundingMethods;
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

namespace ISPServicesPro.MoneyTransactions
{
    public abstract class EfCoreMoneyTransactionRepositoryBase : EfCoreRepository<ISPServicesProDbContext, MoneyTransaction, Guid>
    {
        public EfCoreMoneyTransactionRepositoryBase(IDbContextProvider<ISPServicesProDbContext> dbContextProvider)
            : base(dbContextProvider)
        {

        }

        public virtual async Task DeleteAllAsync(
            string? filterText = null,
                        double? valueMin = null,
            double? valueMax = null,
            double? creditBeforeMin = null,
            double? creditBeforeMax = null,
            double? creditAfterMin = null,
            double? creditAfterMax = null,
            string? notes = null,
            bool? smsStatus = null,
            string? msg = null,
            Guid? fundingMethodId = null,
            Guid? personId = null,
            CancellationToken cancellationToken = default)
        {
            var query = await GetQueryForNavigationPropertiesAsync();

            query = ApplyFilter(query, filterText, valueMin, valueMax, creditBeforeMin, creditBeforeMax, creditAfterMin, creditAfterMax, notes, smsStatus, msg, fundingMethodId, personId);

            var ids = query.Select(x => x.MoneyTransaction.Id);
            await DeleteManyAsync(ids, cancellationToken: GetCancellationToken(cancellationToken));
        }

        public virtual async Task<MoneyTransactionWithNavigationProperties> GetWithNavigationPropertiesAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var dbContext = await GetDbContextAsync();

            return (await GetDbSetAsync()).Where(b => b.Id == id)
                .Select(moneyTransaction => new MoneyTransactionWithNavigationProperties
                {
                    MoneyTransaction = moneyTransaction,
                    FundingMethod = dbContext.Set<FundingMethod>().FirstOrDefault(c => c.Id == moneyTransaction.FundingMethodId),
                    Person = dbContext.Set<Person>().FirstOrDefault(c => c.Id == moneyTransaction.PersonId)
                }).FirstOrDefault();
        }

        public virtual async Task<List<MoneyTransactionWithNavigationProperties>> GetListWithNavigationPropertiesAsync(
            string? filterText = null,
            double? valueMin = null,
            double? valueMax = null,
            double? creditBeforeMin = null,
            double? creditBeforeMax = null,
            double? creditAfterMin = null,
            double? creditAfterMax = null,
            string? notes = null,
            bool? smsStatus = null,
            string? msg = null,
            Guid? fundingMethodId = null,
            Guid? personId = null,
            string? sorting = null,
            int maxResultCount = int.MaxValue,
            int skipCount = 0,
            CancellationToken cancellationToken = default)
        {
            var query = await GetQueryForNavigationPropertiesAsync();
            query = ApplyFilter(query, filterText, valueMin, valueMax, creditBeforeMin, creditBeforeMax, creditAfterMin, creditAfterMax, notes, smsStatus, msg, fundingMethodId, personId);
            query = query.OrderBy(string.IsNullOrWhiteSpace(sorting) ? MoneyTransactionConsts.GetDefaultSorting(true) : sorting);
            return await query.PageBy(skipCount, maxResultCount).ToListAsync(cancellationToken);
        }

        protected virtual async Task<IQueryable<MoneyTransactionWithNavigationProperties>> GetQueryForNavigationPropertiesAsync()
        {
            return from moneyTransaction in (await GetDbSetAsync())
                   join fundingMethod in (await GetDbContextAsync()).Set<FundingMethod>() on moneyTransaction.FundingMethodId equals fundingMethod.Id into fundingMethods
                   from fundingMethod in fundingMethods.DefaultIfEmpty()
                   join person in (await GetDbContextAsync()).Set<Person>() on moneyTransaction.PersonId equals person.Id into people
                   from person in people.DefaultIfEmpty()
                   select new MoneyTransactionWithNavigationProperties
                   {
                       MoneyTransaction = moneyTransaction,
                       FundingMethod = fundingMethod,
                       Person = person
                   };
        }

        protected virtual IQueryable<MoneyTransactionWithNavigationProperties> ApplyFilter(
            IQueryable<MoneyTransactionWithNavigationProperties> query,
            string? filterText,
            double? valueMin = null,
            double? valueMax = null,
            double? creditBeforeMin = null,
            double? creditBeforeMax = null,
            double? creditAfterMin = null,
            double? creditAfterMax = null,
            string? notes = null,
            bool? smsStatus = null,
            string? msg = null,
            Guid? fundingMethodId = null,
            Guid? personId = null)
        {
            return query
                .WhereIf(!string.IsNullOrWhiteSpace(filterText), e => e.MoneyTransaction.Notes!.Contains(filterText!) || e.MoneyTransaction.Msg!.Contains(filterText!))
                    .WhereIf(valueMin.HasValue, e => e.MoneyTransaction.Value >= valueMin!.Value)
                    .WhereIf(valueMax.HasValue, e => e.MoneyTransaction.Value <= valueMax!.Value)
                    .WhereIf(creditBeforeMin.HasValue, e => e.MoneyTransaction.CreditBefore >= creditBeforeMin!.Value)
                    .WhereIf(creditBeforeMax.HasValue, e => e.MoneyTransaction.CreditBefore <= creditBeforeMax!.Value)
                    .WhereIf(creditAfterMin.HasValue, e => e.MoneyTransaction.CreditAfter >= creditAfterMin!.Value)
                    .WhereIf(creditAfterMax.HasValue, e => e.MoneyTransaction.CreditAfter <= creditAfterMax!.Value)
                    .WhereIf(!string.IsNullOrWhiteSpace(notes), e => e.MoneyTransaction.Notes.Contains(notes))
                    .WhereIf(smsStatus.HasValue, e => e.MoneyTransaction.SmsStatus == smsStatus)
                    .WhereIf(!string.IsNullOrWhiteSpace(msg), e => e.MoneyTransaction.Msg.Contains(msg))
                    .WhereIf(fundingMethodId != null && fundingMethodId != Guid.Empty, e => e.FundingMethod != null && e.FundingMethod.Id == fundingMethodId)
                    .WhereIf(personId != null && personId != Guid.Empty, e => e.Person != null && e.Person.Id == personId);
        }

        public virtual async Task<List<MoneyTransaction>> GetListAsync(
            string? filterText = null,
            double? valueMin = null,
            double? valueMax = null,
            double? creditBeforeMin = null,
            double? creditBeforeMax = null,
            double? creditAfterMin = null,
            double? creditAfterMax = null,
            string? notes = null,
            bool? smsStatus = null,
            string? msg = null,
            string? sorting = null,
            int maxResultCount = int.MaxValue,
            int skipCount = 0,
            CancellationToken cancellationToken = default)
        {
            var query = ApplyFilter((await GetQueryableAsync()), filterText, valueMin, valueMax, creditBeforeMin, creditBeforeMax, creditAfterMin, creditAfterMax, notes, smsStatus, msg);
            query = query.OrderBy(string.IsNullOrWhiteSpace(sorting) ? MoneyTransactionConsts.GetDefaultSorting(false) : sorting);
            return await query.PageBy(skipCount, maxResultCount).ToListAsync(cancellationToken);
        }

        public virtual async Task<long> GetCountAsync(
            string? filterText = null,
            double? valueMin = null,
            double? valueMax = null,
            double? creditBeforeMin = null,
            double? creditBeforeMax = null,
            double? creditAfterMin = null,
            double? creditAfterMax = null,
            string? notes = null,
            bool? smsStatus = null,
            string? msg = null,
            Guid? fundingMethodId = null,
            Guid? personId = null,
            CancellationToken cancellationToken = default)
        {
            var query = await GetQueryForNavigationPropertiesAsync();
            query = ApplyFilter(query, filterText, valueMin, valueMax, creditBeforeMin, creditBeforeMax, creditAfterMin, creditAfterMax, notes, smsStatus, msg, fundingMethodId, personId);
            return await query.LongCountAsync(GetCancellationToken(cancellationToken));
        }

        protected virtual IQueryable<MoneyTransaction> ApplyFilter(
            IQueryable<MoneyTransaction> query,
            string? filterText = null,
            double? valueMin = null,
            double? valueMax = null,
            double? creditBeforeMin = null,
            double? creditBeforeMax = null,
            double? creditAfterMin = null,
            double? creditAfterMax = null,
            string? notes = null,
            bool? smsStatus = null,
            string? msg = null)
        {
            return query
                    .WhereIf(!string.IsNullOrWhiteSpace(filterText), e => e.Notes!.Contains(filterText!) || e.Msg!.Contains(filterText!))
                    .WhereIf(valueMin.HasValue, e => e.Value >= valueMin!.Value)
                    .WhereIf(valueMax.HasValue, e => e.Value <= valueMax!.Value)
                    .WhereIf(creditBeforeMin.HasValue, e => e.CreditBefore >= creditBeforeMin!.Value)
                    .WhereIf(creditBeforeMax.HasValue, e => e.CreditBefore <= creditBeforeMax!.Value)
                    .WhereIf(creditAfterMin.HasValue, e => e.CreditAfter >= creditAfterMin!.Value)
                    .WhereIf(creditAfterMax.HasValue, e => e.CreditAfter <= creditAfterMax!.Value)
                    .WhereIf(!string.IsNullOrWhiteSpace(notes), e => e.Notes.Contains(notes))
                    .WhereIf(smsStatus.HasValue, e => e.SmsStatus == smsStatus)
                    .WhereIf(!string.IsNullOrWhiteSpace(msg), e => e.Msg.Contains(msg));
        }
    }
}