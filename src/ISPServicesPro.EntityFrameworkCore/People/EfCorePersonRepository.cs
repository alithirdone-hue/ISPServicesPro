using Volo.Abp.Identity;
using Volo.Abp.Identity;
using ISPServicesPro.Regions;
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

namespace ISPServicesPro.People
{
    public abstract class EfCorePersonRepositoryBase : EfCoreRepository<ISPServicesProDbContext, Person, Guid>
    {
        public EfCorePersonRepositoryBase(IDbContextProvider<ISPServicesProDbContext> dbContextProvider)
            : base(dbContextProvider)
        {

        }

        public virtual async Task DeleteAllAsync(
            string? filterText = null,
                        string? userName = null,
            string? firstName = null,
            string? lastName = null,
            string? fullNameArabic = null,
            string? mobile = null,
            string? phone = null,
            DateOnly? birthDateMin = null,
            DateOnly? birthDateMax = null,
            int? minBalanceMin = null,
            int? minBalanceMax = null,
            int? balanceMin = null,
            int? balanceMax = null,
            string? address = null,
            string? posName = null,
            bool? isClosed = null,
            DateOnly? closedDateMin = null,
            DateOnly? closedDateMax = null,
            int? orderMin = null,
            int? orderMax = null,
            bool? isActive = null,
            Guid? regionId = null,
            Guid? identityUserId = null,
            Guid? identityRoleId = null,
            CancellationToken cancellationToken = default)
        {
            var query = await GetQueryForNavigationPropertiesAsync();

            query = ApplyFilter(query, filterText, userName, firstName, lastName, fullNameArabic, mobile, phone, birthDateMin, birthDateMax, minBalanceMin, minBalanceMax, balanceMin, balanceMax, address, posName, isClosed, closedDateMin, closedDateMax, orderMin, orderMax, isActive, regionId, identityUserId, identityRoleId);

            var ids = query.Select(x => x.Person.Id);
            await DeleteManyAsync(ids, cancellationToken: GetCancellationToken(cancellationToken));
        }

        public virtual async Task<PersonWithNavigationProperties> GetWithNavigationPropertiesAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var dbContext = await GetDbContextAsync();

            return (await GetDbSetAsync()).Where(b => b.Id == id)
                .Select(person => new PersonWithNavigationProperties
                {
                    Person = person,
                    Region = dbContext.Set<Region>().FirstOrDefault(c => c.Id == person.RegionId),
                    IdentityUser = dbContext.Set<IdentityUser>().FirstOrDefault(c => c.Id == person.IdentityUserId),
                    IdentityRole = dbContext.Set<IdentityRole>().FirstOrDefault(c => c.Id == person.IdentityRoleId)
                }).FirstOrDefault();
        }

        public virtual async Task<List<PersonWithNavigationProperties>> GetListWithNavigationPropertiesAsync(
            string? filterText = null,
            string? userName = null,
            string? firstName = null,
            string? lastName = null,
            string? fullNameArabic = null,
            string? mobile = null,
            string? phone = null,
            DateOnly? birthDateMin = null,
            DateOnly? birthDateMax = null,
            int? minBalanceMin = null,
            int? minBalanceMax = null,
            int? balanceMin = null,
            int? balanceMax = null,
            string? address = null,
            string? posName = null,
            bool? isClosed = null,
            DateOnly? closedDateMin = null,
            DateOnly? closedDateMax = null,
            int? orderMin = null,
            int? orderMax = null,
            bool? isActive = null,
            Guid? regionId = null,
            Guid? identityUserId = null,
            Guid? identityRoleId = null,
            string? sorting = null,
            int maxResultCount = int.MaxValue,
            int skipCount = 0,
            CancellationToken cancellationToken = default)
        {
            var query = await GetQueryForNavigationPropertiesAsync();
            query = ApplyFilter(query, filterText, userName, firstName, lastName, fullNameArabic, mobile, phone, birthDateMin, birthDateMax, minBalanceMin, minBalanceMax, balanceMin, balanceMax, address, posName, isClosed, closedDateMin, closedDateMax, orderMin, orderMax, isActive, regionId, identityUserId, identityRoleId);
            query = query.OrderBy(string.IsNullOrWhiteSpace(sorting) ? PersonConsts.GetDefaultSorting(true) : sorting);
            return await query.PageBy(skipCount, maxResultCount).ToListAsync(cancellationToken);
        }

        protected virtual async Task<IQueryable<PersonWithNavigationProperties>> GetQueryForNavigationPropertiesAsync()
        {
            return from person in (await GetDbSetAsync())
                   join region in (await GetDbContextAsync()).Set<Region>() on person.RegionId equals region.Id into regions
                   from region in regions.DefaultIfEmpty()
                   join identityUser in (await GetDbContextAsync()).Set<IdentityUser>() on person.IdentityUserId equals identityUser.Id into identityUsers
                   from identityUser in identityUsers.DefaultIfEmpty()
                   join identityRole in (await GetDbContextAsync()).Set<IdentityRole>() on person.IdentityRoleId equals identityRole.Id into identityRoles
                   from identityRole in identityRoles.DefaultIfEmpty()
                   select new PersonWithNavigationProperties
                   {
                       Person = person,
                       Region = region,
                       IdentityUser = identityUser,
                       IdentityRole = identityRole
                   };
        }

        protected virtual IQueryable<PersonWithNavigationProperties> ApplyFilter(
            IQueryable<PersonWithNavigationProperties> query,
            string? filterText,
            string? userName = null,
            string? firstName = null,
            string? lastName = null,
            string? fullNameArabic = null,
            string? mobile = null,
            string? phone = null,
            DateOnly? birthDateMin = null,
            DateOnly? birthDateMax = null,
            int? minBalanceMin = null,
            int? minBalanceMax = null,
            int? balanceMin = null,
            int? balanceMax = null,
            string? address = null,
            string? posName = null,
            bool? isClosed = null,
            DateOnly? closedDateMin = null,
            DateOnly? closedDateMax = null,
            int? orderMin = null,
            int? orderMax = null,
            bool? isActive = null,
            Guid? regionId = null,
            Guid? identityUserId = null,
            Guid? identityRoleId = null)
        {
            return query
                .WhereIf(!string.IsNullOrWhiteSpace(filterText), e => e.Person.UserName!.Contains(filterText!) || e.Person.FirstName!.Contains(filterText!) || e.Person.LastName!.Contains(filterText!) || e.Person.FullNameArabic!.Contains(filterText!) || e.Person.Mobile!.Contains(filterText!) || e.Person.Phone!.Contains(filterText!) || e.Person.Address!.Contains(filterText!) || e.Person.PosName!.Contains(filterText!))
                    .WhereIf(!string.IsNullOrWhiteSpace(userName), e => e.Person.UserName.Contains(userName))
                    .WhereIf(!string.IsNullOrWhiteSpace(firstName), e => e.Person.FirstName.Contains(firstName))
                    .WhereIf(!string.IsNullOrWhiteSpace(lastName), e => e.Person.LastName.Contains(lastName))
                    .WhereIf(!string.IsNullOrWhiteSpace(fullNameArabic), e => e.Person.FullNameArabic.Contains(fullNameArabic))
                    .WhereIf(!string.IsNullOrWhiteSpace(mobile), e => e.Person.Mobile.Contains(mobile))
                    .WhereIf(!string.IsNullOrWhiteSpace(phone), e => e.Person.Phone.Contains(phone))
                    .WhereIf(birthDateMin.HasValue, e => e.Person.BirthDate >= birthDateMin!.Value)
                    .WhereIf(birthDateMax.HasValue, e => e.Person.BirthDate <= birthDateMax!.Value)
                    .WhereIf(minBalanceMin.HasValue, e => e.Person.MinBalance >= minBalanceMin!.Value)
                    .WhereIf(minBalanceMax.HasValue, e => e.Person.MinBalance <= minBalanceMax!.Value)
                    .WhereIf(balanceMin.HasValue, e => e.Person.Balance >= balanceMin!.Value)
                    .WhereIf(balanceMax.HasValue, e => e.Person.Balance <= balanceMax!.Value)
                    .WhereIf(!string.IsNullOrWhiteSpace(address), e => e.Person.Address.Contains(address))
                    .WhereIf(!string.IsNullOrWhiteSpace(posName), e => e.Person.PosName.Contains(posName))
                    .WhereIf(isClosed.HasValue, e => e.Person.IsClosed == isClosed)
                    .WhereIf(closedDateMin.HasValue, e => e.Person.ClosedDate >= closedDateMin!.Value)
                    .WhereIf(closedDateMax.HasValue, e => e.Person.ClosedDate <= closedDateMax!.Value)
                    .WhereIf(orderMin.HasValue, e => e.Person.Order >= orderMin!.Value)
                    .WhereIf(orderMax.HasValue, e => e.Person.Order <= orderMax!.Value)
                    .WhereIf(isActive.HasValue, e => e.Person.IsActive == isActive)
                    .WhereIf(regionId != null && regionId != Guid.Empty, e => e.Region != null && e.Region.Id == regionId)
                    .WhereIf(identityUserId != null && identityUserId != Guid.Empty, e => e.IdentityUser != null && e.IdentityUser.Id == identityUserId)
                    .WhereIf(identityRoleId != null && identityRoleId != Guid.Empty, e => e.IdentityRole != null && e.IdentityRole.Id == identityRoleId);
        }

        public virtual async Task<List<Person>> GetListAsync(
            string? filterText = null,
            string? userName = null,
            string? firstName = null,
            string? lastName = null,
            string? fullNameArabic = null,
            string? mobile = null,
            string? phone = null,
            DateOnly? birthDateMin = null,
            DateOnly? birthDateMax = null,
            int? minBalanceMin = null,
            int? minBalanceMax = null,
            int? balanceMin = null,
            int? balanceMax = null,
            string? address = null,
            string? posName = null,
            bool? isClosed = null,
            DateOnly? closedDateMin = null,
            DateOnly? closedDateMax = null,
            int? orderMin = null,
            int? orderMax = null,
            bool? isActive = null,
            string? sorting = null,
            int maxResultCount = int.MaxValue,
            int skipCount = 0,
            CancellationToken cancellationToken = default)
        {
            var query = ApplyFilter((await GetQueryableAsync()), filterText, userName, firstName, lastName, fullNameArabic, mobile, phone, birthDateMin, birthDateMax, minBalanceMin, minBalanceMax, balanceMin, balanceMax, address, posName, isClosed, closedDateMin, closedDateMax, orderMin, orderMax, isActive);
            query = query.OrderBy(string.IsNullOrWhiteSpace(sorting) ? PersonConsts.GetDefaultSorting(false) : sorting);
            return await query.PageBy(skipCount, maxResultCount).ToListAsync(cancellationToken);
        }

        public virtual async Task<long> GetCountAsync(
            string? filterText = null,
            string? userName = null,
            string? firstName = null,
            string? lastName = null,
            string? fullNameArabic = null,
            string? mobile = null,
            string? phone = null,
            DateOnly? birthDateMin = null,
            DateOnly? birthDateMax = null,
            int? minBalanceMin = null,
            int? minBalanceMax = null,
            int? balanceMin = null,
            int? balanceMax = null,
            string? address = null,
            string? posName = null,
            bool? isClosed = null,
            DateOnly? closedDateMin = null,
            DateOnly? closedDateMax = null,
            int? orderMin = null,
            int? orderMax = null,
            bool? isActive = null,
            Guid? regionId = null,
            Guid? identityUserId = null,
            Guid? identityRoleId = null,
            CancellationToken cancellationToken = default)
        {
            var query = await GetQueryForNavigationPropertiesAsync();
            query = ApplyFilter(query, filterText, userName, firstName, lastName, fullNameArabic, mobile, phone, birthDateMin, birthDateMax, minBalanceMin, minBalanceMax, balanceMin, balanceMax, address, posName, isClosed, closedDateMin, closedDateMax, orderMin, orderMax, isActive, regionId, identityUserId, identityRoleId);
            return await query.LongCountAsync(GetCancellationToken(cancellationToken));
        }

        protected virtual IQueryable<Person> ApplyFilter(
            IQueryable<Person> query,
            string? filterText = null,
            string? userName = null,
            string? firstName = null,
            string? lastName = null,
            string? fullNameArabic = null,
            string? mobile = null,
            string? phone = null,
            DateOnly? birthDateMin = null,
            DateOnly? birthDateMax = null,
            int? minBalanceMin = null,
            int? minBalanceMax = null,
            int? balanceMin = null,
            int? balanceMax = null,
            string? address = null,
            string? posName = null,
            bool? isClosed = null,
            DateOnly? closedDateMin = null,
            DateOnly? closedDateMax = null,
            int? orderMin = null,
            int? orderMax = null,
            bool? isActive = null)
        {
            return query
                    .WhereIf(!string.IsNullOrWhiteSpace(filterText), e => e.UserName!.Contains(filterText!) || e.FirstName!.Contains(filterText!) || e.LastName!.Contains(filterText!) || e.FullNameArabic!.Contains(filterText!) || e.Mobile!.Contains(filterText!) || e.Phone!.Contains(filterText!) || e.Address!.Contains(filterText!) || e.PosName!.Contains(filterText!))
                    .WhereIf(!string.IsNullOrWhiteSpace(userName), e => e.UserName.Contains(userName))
                    .WhereIf(!string.IsNullOrWhiteSpace(firstName), e => e.FirstName.Contains(firstName))
                    .WhereIf(!string.IsNullOrWhiteSpace(lastName), e => e.LastName.Contains(lastName))
                    .WhereIf(!string.IsNullOrWhiteSpace(fullNameArabic), e => e.FullNameArabic.Contains(fullNameArabic))
                    .WhereIf(!string.IsNullOrWhiteSpace(mobile), e => e.Mobile.Contains(mobile))
                    .WhereIf(!string.IsNullOrWhiteSpace(phone), e => e.Phone.Contains(phone))
                    .WhereIf(birthDateMin.HasValue, e => e.BirthDate >= birthDateMin!.Value)
                    .WhereIf(birthDateMax.HasValue, e => e.BirthDate <= birthDateMax!.Value)
                    .WhereIf(minBalanceMin.HasValue, e => e.MinBalance >= minBalanceMin!.Value)
                    .WhereIf(minBalanceMax.HasValue, e => e.MinBalance <= minBalanceMax!.Value)
                    .WhereIf(balanceMin.HasValue, e => e.Balance >= balanceMin!.Value)
                    .WhereIf(balanceMax.HasValue, e => e.Balance <= balanceMax!.Value)
                    .WhereIf(!string.IsNullOrWhiteSpace(address), e => e.Address.Contains(address))
                    .WhereIf(!string.IsNullOrWhiteSpace(posName), e => e.PosName.Contains(posName))
                    .WhereIf(isClosed.HasValue, e => e.IsClosed == isClosed)
                    .WhereIf(closedDateMin.HasValue, e => e.ClosedDate >= closedDateMin!.Value)
                    .WhereIf(closedDateMax.HasValue, e => e.ClosedDate <= closedDateMax!.Value)
                    .WhereIf(orderMin.HasValue, e => e.Order >= orderMin!.Value)
                    .WhereIf(orderMax.HasValue, e => e.Order <= orderMax!.Value)
                    .WhereIf(isActive.HasValue, e => e.IsActive == isActive);
        }
    }
}