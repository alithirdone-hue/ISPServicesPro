using ISPServicesPro.Provinces;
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

namespace ISPServicesPro.Regions
{
    public abstract class EfCoreRegionRepositoryBase : EfCoreRepository<ISPServicesProDbContext, Region, Guid>
    {
        public EfCoreRegionRepositoryBase(IDbContextProvider<ISPServicesProDbContext> dbContextProvider)
            : base(dbContextProvider)
        {

        }

        public virtual async Task DeleteAllAsync(
            string? filterText = null,
                        string? name = null,
            int? orderMin = null,
            int? orderMax = null,
            bool? isActive = null,
            Guid? provinceId = null,
            CancellationToken cancellationToken = default)
        {
            var query = await GetQueryForNavigationPropertiesAsync();

            query = ApplyFilter(query, filterText, name, orderMin, orderMax, isActive, provinceId);

            var ids = query.Select(x => x.Region.Id);
            await DeleteManyAsync(ids, cancellationToken: GetCancellationToken(cancellationToken));
        }

        public virtual async Task<RegionWithNavigationProperties> GetWithNavigationPropertiesAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var dbContext = await GetDbContextAsync();

            return (await GetDbSetAsync()).Where(b => b.Id == id)
                .Select(region => new RegionWithNavigationProperties
                {
                    Region = region,
                    Province = dbContext.Set<Province>().FirstOrDefault(c => c.Id == region.ProvinceId)
                }).FirstOrDefault();
        }

        public virtual async Task<List<RegionWithNavigationProperties>> GetListWithNavigationPropertiesAsync(
            string? filterText = null,
            string? name = null,
            int? orderMin = null,
            int? orderMax = null,
            bool? isActive = null,
            Guid? provinceId = null,
            string? sorting = null,
            int maxResultCount = int.MaxValue,
            int skipCount = 0,
            CancellationToken cancellationToken = default)
        {
            var query = await GetQueryForNavigationPropertiesAsync();
            query = ApplyFilter(query, filterText, name, orderMin, orderMax, isActive, provinceId);
            query = query.OrderBy(string.IsNullOrWhiteSpace(sorting) ? RegionConsts.GetDefaultSorting(true) : sorting);
            return await query.PageBy(skipCount, maxResultCount).ToListAsync(cancellationToken);
        }

        protected virtual async Task<IQueryable<RegionWithNavigationProperties>> GetQueryForNavigationPropertiesAsync()
        {
            return from region in (await GetDbSetAsync())
                   join province in (await GetDbContextAsync()).Set<Province>() on region.ProvinceId equals province.Id into provinces
                   from province in provinces.DefaultIfEmpty()
                   select new RegionWithNavigationProperties
                   {
                       Region = region,
                       Province = province
                   };
        }

        protected virtual IQueryable<RegionWithNavigationProperties> ApplyFilter(
            IQueryable<RegionWithNavigationProperties> query,
            string? filterText,
            string? name = null,
            int? orderMin = null,
            int? orderMax = null,
            bool? isActive = null,
            Guid? provinceId = null)
        {
            return query
                .WhereIf(!string.IsNullOrWhiteSpace(filterText), e => e.Region.Name!.Contains(filterText!))
                    .WhereIf(!string.IsNullOrWhiteSpace(name), e => e.Region.Name.Contains(name))
                    .WhereIf(orderMin.HasValue, e => e.Region.Order >= orderMin!.Value)
                    .WhereIf(orderMax.HasValue, e => e.Region.Order <= orderMax!.Value)
                    .WhereIf(isActive.HasValue, e => e.Region.IsActive == isActive)
                    .WhereIf(provinceId != null && provinceId != Guid.Empty, e => e.Province != null && e.Province.Id == provinceId);
        }

        public virtual async Task<List<Region>> GetListAsync(
            string? filterText = null,
            string? name = null,
            int? orderMin = null,
            int? orderMax = null,
            bool? isActive = null,
            string? sorting = null,
            int maxResultCount = int.MaxValue,
            int skipCount = 0,
            CancellationToken cancellationToken = default)
        {
            var query = ApplyFilter((await GetQueryableAsync()), filterText, name, orderMin, orderMax, isActive);
            query = query.OrderBy(string.IsNullOrWhiteSpace(sorting) ? RegionConsts.GetDefaultSorting(false) : sorting);
            return await query.PageBy(skipCount, maxResultCount).ToListAsync(cancellationToken);
        }

        public virtual async Task<long> GetCountAsync(
            string? filterText = null,
            string? name = null,
            int? orderMin = null,
            int? orderMax = null,
            bool? isActive = null,
            Guid? provinceId = null,
            CancellationToken cancellationToken = default)
        {
            var query = await GetQueryForNavigationPropertiesAsync();
            query = ApplyFilter(query, filterText, name, orderMin, orderMax, isActive, provinceId);
            return await query.LongCountAsync(GetCancellationToken(cancellationToken));
        }

        protected virtual IQueryable<Region> ApplyFilter(
            IQueryable<Region> query,
            string? filterText = null,
            string? name = null,
            int? orderMin = null,
            int? orderMax = null,
            bool? isActive = null)
        {
            return query
                    .WhereIf(!string.IsNullOrWhiteSpace(filterText), e => e.Name!.Contains(filterText!))
                    .WhereIf(!string.IsNullOrWhiteSpace(name), e => e.Name.Contains(name))
                    .WhereIf(orderMin.HasValue, e => e.Order >= orderMin!.Value)
                    .WhereIf(orderMax.HasValue, e => e.Order <= orderMax!.Value)
                    .WhereIf(isActive.HasValue, e => e.IsActive == isActive);
        }
    }
}