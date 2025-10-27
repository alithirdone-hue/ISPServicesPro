using ISPServicesPro.Shared;
using Volo.Abp.Identity;
using ISPServicesPro.Regions;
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
using ISPServicesPro.People;
using MiniExcelLibs;
using Volo.Abp.Content;
using Volo.Abp.Authorization;
using Volo.Abp.Caching;
using Microsoft.Extensions.Caching.Distributed;
using ISPServicesPro.Shared;

namespace ISPServicesPro.People
{

    [Authorize(ISPServicesProPermissions.People.Default)]
    public abstract class PeopleAppServiceBase : ISPServicesProAppService
    {
        protected IDistributedCache<PersonDownloadTokenCacheItem, string> _downloadTokenCache;
        protected IPersonRepository _personRepository;
        protected PersonManager _personManager;

        protected IRepository<ISPServicesPro.Regions.Region, Guid> _regionRepository;
        protected IRepository<Volo.Abp.Identity.IdentityUser, Guid> _identityUserRepository;
        protected IRepository<Volo.Abp.Identity.IdentityRole, Guid> _identityRoleRepository;

        public PeopleAppServiceBase(IPersonRepository personRepository, PersonManager personManager, IDistributedCache<PersonDownloadTokenCacheItem, string> downloadTokenCache, IRepository<ISPServicesPro.Regions.Region, Guid> regionRepository, IRepository<Volo.Abp.Identity.IdentityUser, Guid> identityUserRepository, IRepository<Volo.Abp.Identity.IdentityRole, Guid> identityRoleRepository)
        {
            _downloadTokenCache = downloadTokenCache;
            _personRepository = personRepository;
            _personManager = personManager; _regionRepository = regionRepository;
            _identityUserRepository = identityUserRepository;
            _identityRoleRepository = identityRoleRepository;

        }

        public virtual async Task<PagedResultDto<PersonWithNavigationPropertiesDto>> GetListAsync(GetPeopleInput input)
        {
            var totalCount = await _personRepository.GetCountAsync(input.FilterText, input.UserName, input.FirstName, input.LastName, input.FullNameArabic, input.Mobile, input.Phone, input.BirthDateMin, input.BirthDateMax, input.MinBalanceMin, input.MinBalanceMax, input.BalanceMin, input.BalanceMax, input.Address, input.PosName, input.IsClosed, input.ClosedDateMin, input.ClosedDateMax, input.OrderMin, input.OrderMax, input.IsActive, input.RegionId, input.IdentityUserId, input.IdentityRoleId);
            var items = await _personRepository.GetListWithNavigationPropertiesAsync(input.FilterText, input.UserName, input.FirstName, input.LastName, input.FullNameArabic, input.Mobile, input.Phone, input.BirthDateMin, input.BirthDateMax, input.MinBalanceMin, input.MinBalanceMax, input.BalanceMin, input.BalanceMax, input.Address, input.PosName, input.IsClosed, input.ClosedDateMin, input.ClosedDateMax, input.OrderMin, input.OrderMax, input.IsActive, input.RegionId, input.IdentityUserId, input.IdentityRoleId, input.Sorting, input.MaxResultCount, input.SkipCount);

            return new PagedResultDto<PersonWithNavigationPropertiesDto>
            {
                TotalCount = totalCount,
                Items = ObjectMapper.Map<List<PersonWithNavigationProperties>, List<PersonWithNavigationPropertiesDto>>(items)
            };
        }

        public virtual async Task<PersonWithNavigationPropertiesDto> GetWithNavigationPropertiesAsync(Guid id)
        {
            return ObjectMapper.Map<PersonWithNavigationProperties, PersonWithNavigationPropertiesDto>
                (await _personRepository.GetWithNavigationPropertiesAsync(id));
        }

        public virtual async Task<PersonDto> GetAsync(Guid id)
        {
            return ObjectMapper.Map<Person, PersonDto>(await _personRepository.GetAsync(id));
        }

        public virtual async Task<PagedResultDto<LookupDto<Guid>>> GetRegionLookupAsync(LookupRequestDto input)
        {
            var query = (await _regionRepository.GetQueryableAsync())
                .WhereIf(!string.IsNullOrWhiteSpace(input.Filter),
                    x => x.Name != null &&
                         x.Name.Contains(input.Filter));

            var lookupData = await query.PageBy(input.SkipCount, input.MaxResultCount).ToDynamicListAsync<ISPServicesPro.Regions.Region>();
            var totalCount = query.Count();
            return new PagedResultDto<LookupDto<Guid>>
            {
                TotalCount = totalCount,
                Items = ObjectMapper.Map<List<ISPServicesPro.Regions.Region>, List<LookupDto<Guid>>>(lookupData)
            };
        }

        public virtual async Task<PagedResultDto<LookupDto<Guid>>> GetIdentityUserLookupAsync(LookupRequestDto input)
        {
            var query = (await _identityUserRepository.GetQueryableAsync())
                .WhereIf(!string.IsNullOrWhiteSpace(input.Filter),
                    x => x.UserName != null &&
                         x.UserName.Contains(input.Filter));

            var lookupData = await query.PageBy(input.SkipCount, input.MaxResultCount).ToDynamicListAsync<Volo.Abp.Identity.IdentityUser>();
            var totalCount = query.Count();
            return new PagedResultDto<LookupDto<Guid>>
            {
                TotalCount = totalCount,
                Items = ObjectMapper.Map<List<Volo.Abp.Identity.IdentityUser>, List<LookupDto<Guid>>>(lookupData)
            };
        }

        public virtual async Task<PagedResultDto<LookupDto<Guid>>> GetIdentityRoleLookupAsync(LookupRequestDto input)
        {
            var query = (await _identityRoleRepository.GetQueryableAsync())
                .WhereIf(!string.IsNullOrWhiteSpace(input.Filter),
                    x => x.Name != null &&
                         x.Name.Contains(input.Filter));

            var lookupData = await query.PageBy(input.SkipCount, input.MaxResultCount).ToDynamicListAsync<Volo.Abp.Identity.IdentityRole>();
            var totalCount = query.Count();
            return new PagedResultDto<LookupDto<Guid>>
            {
                TotalCount = totalCount,
                Items = ObjectMapper.Map<List<Volo.Abp.Identity.IdentityRole>, List<LookupDto<Guid>>>(lookupData)
            };
        }

        [Authorize(ISPServicesProPermissions.People.Delete)]
        public virtual async Task DeleteAsync(Guid id)
        {
            await _personRepository.DeleteAsync(id);
        }

        [Authorize(ISPServicesProPermissions.People.Create)]
        public virtual async Task<PersonDto> CreateAsync(PersonCreateDto input)
        {
            if (input.RegionId == default)
            {
                throw new UserFriendlyException(L["The {0} field is required.", L["Region"]]);
            }
            if (input.IdentityUserId == default)
            {
                throw new UserFriendlyException(L["The {0} field is required.", L["IdentityUser"]]);
            }
            if (input.IdentityRoleId == default)
            {
                throw new UserFriendlyException(L["The {0} field is required.", L["IdentityRole"]]);
            }

            var person = await _personManager.CreateAsync(
            input.RegionId, input.IdentityUserId, input.IdentityRoleId, input.UserName, input.FirstName, input.LastName, input.FullNameArabic, input.Mobile, input.Phone, input.MinBalance, input.Balance, input.Address, input.IsClosed, input.Order, input.IsActive, input.BirthDate, input.PosName, input.ClosedDate
            );

            return ObjectMapper.Map<Person, PersonDto>(person);
        }

        [Authorize(ISPServicesProPermissions.People.Edit)]
        public virtual async Task<PersonDto> UpdateAsync(Guid id, PersonUpdateDto input)
        {
            if (input.RegionId == default)
            {
                throw new UserFriendlyException(L["The {0} field is required.", L["Region"]]);
            }
            if (input.IdentityUserId == default)
            {
                throw new UserFriendlyException(L["The {0} field is required.", L["IdentityUser"]]);
            }
            if (input.IdentityRoleId == default)
            {
                throw new UserFriendlyException(L["The {0} field is required.", L["IdentityRole"]]);
            }

            var person = await _personManager.UpdateAsync(
            id,
            input.RegionId, input.IdentityUserId, input.IdentityRoleId, input.UserName, input.FirstName, input.LastName, input.FullNameArabic, input.Mobile, input.Phone, input.MinBalance, input.Balance, input.Address, input.IsClosed, input.Order, input.IsActive, input.BirthDate, input.PosName, input.ClosedDate, input.ConcurrencyStamp
            );

            return ObjectMapper.Map<Person, PersonDto>(person);
        }

        [AllowAnonymous]
        public virtual async Task<IRemoteStreamContent> GetListAsExcelFileAsync(PersonExcelDownloadDto input)
        {
            var downloadToken = await _downloadTokenCache.GetAsync(input.DownloadToken);
            if (downloadToken == null || input.DownloadToken != downloadToken.Token)
            {
                throw new AbpAuthorizationException("Invalid download token: " + input.DownloadToken);
            }

            var people = await _personRepository.GetListWithNavigationPropertiesAsync(input.FilterText, input.UserName, input.FirstName, input.LastName, input.FullNameArabic, input.Mobile, input.Phone, input.BirthDateMin, input.BirthDateMax, input.MinBalanceMin, input.MinBalanceMax, input.BalanceMin, input.BalanceMax, input.Address, input.PosName, input.IsClosed, input.ClosedDateMin, input.ClosedDateMax, input.OrderMin, input.OrderMax, input.IsActive, input.RegionId, input.IdentityUserId, input.IdentityRoleId);
            var items = people.Select(item => new
            {
                UserName = item.Person.UserName,
                FirstName = item.Person.FirstName,
                LastName = item.Person.LastName,
                FullNameArabic = item.Person.FullNameArabic,
                Mobile = item.Person.Mobile,
                Phone = item.Person.Phone,
                BirthDate = item.Person.BirthDate,
                MinBalance = item.Person.MinBalance,
                Balance = item.Person.Balance,
                Address = item.Person.Address,
                PosName = item.Person.PosName,
                IsClosed = item.Person.IsClosed,
                ClosedDate = item.Person.ClosedDate,
                Order = item.Person.Order,
                IsActive = item.Person.IsActive,

                Region = item.Region?.Name,
                IdentityUser = item.IdentityUser?.UserName,
                IdentityRole = item.IdentityRole?.Name,

            });

            var memoryStream = new MemoryStream();
            await memoryStream.SaveAsAsync(items);
            memoryStream.Seek(0, SeekOrigin.Begin);

            return new RemoteStreamContent(memoryStream, "People.xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
        }

        [Authorize(ISPServicesProPermissions.People.Delete)]
        public virtual async Task DeleteByIdsAsync(List<Guid> personIds)
        {
            await _personRepository.DeleteManyAsync(personIds);
        }

        [Authorize(ISPServicesProPermissions.People.Delete)]
        public virtual async Task DeleteAllAsync(GetPeopleInput input)
        {
            await _personRepository.DeleteAllAsync(input.FilterText, input.UserName, input.FirstName, input.LastName, input.FullNameArabic, input.Mobile, input.Phone, input.BirthDateMin, input.BirthDateMax, input.MinBalanceMin, input.MinBalanceMax, input.BalanceMin, input.BalanceMax, input.Address, input.PosName, input.IsClosed, input.ClosedDateMin, input.ClosedDateMax, input.OrderMin, input.OrderMax, input.IsActive, input.RegionId, input.IdentityUserId, input.IdentityRoleId);
        }
        public virtual async Task<ISPServicesPro.Shared.DownloadTokenResultDto> GetDownloadTokenAsync()
        {
            var token = Guid.NewGuid().ToString("N");

            await _downloadTokenCache.SetAsync(
                token,
                new PersonDownloadTokenCacheItem { Token = token },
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