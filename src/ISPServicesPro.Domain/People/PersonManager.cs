using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using JetBrains.Annotations;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Services;
using Volo.Abp.Data;

namespace ISPServicesPro.People
{
    public abstract class PersonManagerBase : DomainService
    {
        protected IPersonRepository _personRepository;

        public PersonManagerBase(IPersonRepository personRepository)
        {
            _personRepository = personRepository;
        }

        public virtual async Task<Person> CreateAsync(
        Guid regionId, Guid identityUserId, Guid identityRoleId, string userName, string firstName, string lastName, string fullNameArabic, string mobile, string phone, int minBalance, int balance, string address, bool isClosed, int order, bool isActive, DateOnly? birthDate = null, string? posName = null, DateOnly? closedDate = null)
        {
            Check.NotNull(regionId, nameof(regionId));
            Check.NotNull(identityUserId, nameof(identityUserId));
            Check.NotNull(identityRoleId, nameof(identityRoleId));
            Check.NotNullOrWhiteSpace(userName, nameof(userName));
            Check.NotNullOrWhiteSpace(firstName, nameof(firstName));
            Check.NotNullOrWhiteSpace(lastName, nameof(lastName));
            Check.NotNullOrWhiteSpace(fullNameArabic, nameof(fullNameArabic));
            Check.NotNullOrWhiteSpace(mobile, nameof(mobile));
            Check.NotNullOrWhiteSpace(phone, nameof(phone));
            Check.NotNullOrWhiteSpace(address, nameof(address));

            var person = new Person(
             GuidGenerator.Create(),
             regionId, identityUserId, identityRoleId, userName, firstName, lastName, fullNameArabic, mobile, phone, minBalance, balance, address, isClosed, order, isActive, birthDate, posName, closedDate
             );

            return await _personRepository.InsertAsync(person);
        }

        public virtual async Task<Person> UpdateAsync(
            Guid id,
            Guid regionId, Guid identityUserId, Guid identityRoleId, string userName, string firstName, string lastName, string fullNameArabic, string mobile, string phone, int minBalance, int balance, string address, bool isClosed, int order, bool isActive, DateOnly? birthDate = null, string? posName = null, DateOnly? closedDate = null, [CanBeNull] string? concurrencyStamp = null
        )
        {
            Check.NotNull(regionId, nameof(regionId));
            Check.NotNull(identityUserId, nameof(identityUserId));
            Check.NotNull(identityRoleId, nameof(identityRoleId));
            Check.NotNullOrWhiteSpace(userName, nameof(userName));
            Check.NotNullOrWhiteSpace(firstName, nameof(firstName));
            Check.NotNullOrWhiteSpace(lastName, nameof(lastName));
            Check.NotNullOrWhiteSpace(fullNameArabic, nameof(fullNameArabic));
            Check.NotNullOrWhiteSpace(mobile, nameof(mobile));
            Check.NotNullOrWhiteSpace(phone, nameof(phone));
            Check.NotNullOrWhiteSpace(address, nameof(address));

            var person = await _personRepository.GetAsync(id);

            person.RegionId = regionId;
            person.IdentityUserId = identityUserId;
            person.IdentityRoleId = identityRoleId;
            person.UserName = userName;
            person.FirstName = firstName;
            person.LastName = lastName;
            person.FullNameArabic = fullNameArabic;
            person.Mobile = mobile;
            person.Phone = phone;
            person.MinBalance = minBalance;
            person.Balance = balance;
            person.Address = address;
            person.IsClosed = isClosed;
            person.Order = order;
            person.IsActive = isActive;
            person.BirthDate = birthDate;
            person.PosName = posName;
            person.ClosedDate = closedDate;

            person.SetConcurrencyStampIfNotNull(concurrencyStamp);
            return await _personRepository.UpdateAsync(person);
        }

    }
}