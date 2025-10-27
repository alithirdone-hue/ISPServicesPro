using ISPServicesPro.Banks;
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

namespace ISPServicesPro.BankBranches
{
    public abstract class EfCoreBankBranchRepositoryBase : EfCoreRepository<ISPServicesProDbContext, BankBranch, Guid>
    {
        public EfCoreBankBranchRepositoryBase(IDbContextProvider<ISPServicesProDbContext> dbContextProvider)
            : base(dbContextProvider)
        {

        }

        public virtual async Task DeleteAllAsync(
            string? filterText = null,
                        string? name = null,
            string? address = null,
            int? orderMin = null,
            int? orderMax = null,
            bool? isActive = null,
            Guid? bankId = null,
            CancellationToken cancellationToken = default)
        {
            var query = await GetQueryForNavigationPropertiesAsync();

            query = ApplyFilter(query, filterText, name, address, orderMin, orderMax, isActive, bankId);

            var ids = query.Select(x => x.BankBranch.Id);
            await DeleteManyAsync(ids, cancellationToken: GetCancellationToken(cancellationToken));
        }

        public virtual async Task<BankBranchWithNavigationProperties> GetWithNavigationPropertiesAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var dbContext = await GetDbContextAsync();

            return (await GetDbSetAsync()).Where(b => b.Id == id)
                .Select(bankBranch => new BankBranchWithNavigationProperties
                {
                    BankBranch = bankBranch,
                    Bank = dbContext.Set<Bank>().FirstOrDefault(c => c.Id == bankBranch.BankId)
                }).FirstOrDefault();
        }

        public virtual async Task<List<BankBranchWithNavigationProperties>> GetListWithNavigationPropertiesAsync(
            string? filterText = null,
            string? name = null,
            string? address = null,
            int? orderMin = null,
            int? orderMax = null,
            bool? isActive = null,
            Guid? bankId = null,
            string? sorting = null,
            int maxResultCount = int.MaxValue,
            int skipCount = 0,
            CancellationToken cancellationToken = default)
        {
            var query = await GetQueryForNavigationPropertiesAsync();
            query = ApplyFilter(query, filterText, name, address, orderMin, orderMax, isActive, bankId);
            query = query.OrderBy(string.IsNullOrWhiteSpace(sorting) ? BankBranchConsts.GetDefaultSorting(true) : sorting);
            return await query.PageBy(skipCount, maxResultCount).ToListAsync(cancellationToken);
        }

        protected virtual async Task<IQueryable<BankBranchWithNavigationProperties>> GetQueryForNavigationPropertiesAsync()
        {
            return from bankBranch in (await GetDbSetAsync())
                   join bank in (await GetDbContextAsync()).Set<Bank>() on bankBranch.BankId equals bank.Id into banks
                   from bank in banks.DefaultIfEmpty()
                   select new BankBranchWithNavigationProperties
                   {
                       BankBranch = bankBranch,
                       Bank = bank
                   };
        }

        protected virtual IQueryable<BankBranchWithNavigationProperties> ApplyFilter(
            IQueryable<BankBranchWithNavigationProperties> query,
            string? filterText,
            string? name = null,
            string? address = null,
            int? orderMin = null,
            int? orderMax = null,
            bool? isActive = null,
            Guid? bankId = null)
        {
            return query
                .WhereIf(!string.IsNullOrWhiteSpace(filterText), e => e.BankBranch.Name!.Contains(filterText!) || e.BankBranch.Address!.Contains(filterText!))
                    .WhereIf(!string.IsNullOrWhiteSpace(name), e => e.BankBranch.Name.Contains(name))
                    .WhereIf(!string.IsNullOrWhiteSpace(address), e => e.BankBranch.Address.Contains(address))
                    .WhereIf(orderMin.HasValue, e => e.BankBranch.Order >= orderMin!.Value)
                    .WhereIf(orderMax.HasValue, e => e.BankBranch.Order <= orderMax!.Value)
                    .WhereIf(isActive.HasValue, e => e.BankBranch.IsActive == isActive)
                    .WhereIf(bankId != null && bankId != Guid.Empty, e => e.Bank != null && e.Bank.Id == bankId);
        }

        public virtual async Task<List<BankBranch>> GetListAsync(
            string? filterText = null,
            string? name = null,
            string? address = null,
            int? orderMin = null,
            int? orderMax = null,
            bool? isActive = null,
            string? sorting = null,
            int maxResultCount = int.MaxValue,
            int skipCount = 0,
            CancellationToken cancellationToken = default)
        {
            var query = ApplyFilter((await GetQueryableAsync()), filterText, name, address, orderMin, orderMax, isActive);
            query = query.OrderBy(string.IsNullOrWhiteSpace(sorting) ? BankBranchConsts.GetDefaultSorting(false) : sorting);
            return await query.PageBy(skipCount, maxResultCount).ToListAsync(cancellationToken);
        }

        public virtual async Task<long> GetCountAsync(
            string? filterText = null,
            string? name = null,
            string? address = null,
            int? orderMin = null,
            int? orderMax = null,
            bool? isActive = null,
            Guid? bankId = null,
            CancellationToken cancellationToken = default)
        {
            var query = await GetQueryForNavigationPropertiesAsync();
            query = ApplyFilter(query, filterText, name, address, orderMin, orderMax, isActive, bankId);
            return await query.LongCountAsync(GetCancellationToken(cancellationToken));
        }

        protected virtual IQueryable<BankBranch> ApplyFilter(
            IQueryable<BankBranch> query,
            string? filterText = null,
            string? name = null,
            string? address = null,
            int? orderMin = null,
            int? orderMax = null,
            bool? isActive = null)
        {
            return query
                    .WhereIf(!string.IsNullOrWhiteSpace(filterText), e => e.Name!.Contains(filterText!) || e.Address!.Contains(filterText!))
                    .WhereIf(!string.IsNullOrWhiteSpace(name), e => e.Name.Contains(name))
                    .WhereIf(!string.IsNullOrWhiteSpace(address), e => e.Address.Contains(address))
                    .WhereIf(orderMin.HasValue, e => e.Order >= orderMin!.Value)
                    .WhereIf(orderMax.HasValue, e => e.Order <= orderMax!.Value)
                    .WhereIf(isActive.HasValue, e => e.IsActive == isActive);
        }
    }
}