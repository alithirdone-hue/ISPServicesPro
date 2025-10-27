using ISPServicesPro.Regions;
using Volo.Abp.Identity;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;
using JetBrains.Annotations;

using Volo.Abp;

namespace ISPServicesPro.People
{
    public abstract class PersonBase : FullAuditedAggregateRoot<Guid>
    {
        [NotNull]
        public virtual string UserName { get; set; }

        [NotNull]
        public virtual string FirstName { get; set; }

        [NotNull]
        public virtual string LastName { get; set; }

        [NotNull]
        public virtual string FullNameArabic { get; set; }

        [NotNull]
        public virtual string Mobile { get; set; }

        [NotNull]
        public virtual string Phone { get; set; }

        public virtual DateOnly? BirthDate { get; set; }

        public virtual int MinBalance { get; set; }

        public virtual int Balance { get; set; }

        [NotNull]
        public virtual string Address { get; set; }

        [CanBeNull]
        public virtual string? PosName { get; set; }

        public virtual bool IsClosed { get; set; }

        public virtual DateOnly? ClosedDate { get; set; }

        public virtual int Order { get; set; }

        public virtual bool IsActive { get; set; }
        public Guid RegionId { get; set; }
        public Guid IdentityUserId { get; set; }
        public Guid IdentityRoleId { get; set; }

        protected PersonBase()
        {

        }

        public PersonBase(Guid id, Guid regionId, Guid identityUserId, Guid identityRoleId, string userName, string firstName, string lastName, string fullNameArabic, string mobile, string phone, int minBalance, int balance, string address, bool isClosed, int order, bool isActive, DateOnly? birthDate = null, string? posName = null, DateOnly? closedDate = null)
        {

            Id = id;
            Check.NotNull(userName, nameof(userName));
            Check.NotNull(firstName, nameof(firstName));
            Check.NotNull(lastName, nameof(lastName));
            Check.NotNull(fullNameArabic, nameof(fullNameArabic));
            Check.NotNull(mobile, nameof(mobile));
            Check.NotNull(phone, nameof(phone));
            Check.NotNull(address, nameof(address));
            UserName = userName;
            FirstName = firstName;
            LastName = lastName;
            FullNameArabic = fullNameArabic;
            Mobile = mobile;
            Phone = phone;
            MinBalance = minBalance;
            Balance = balance;
            Address = address;
            IsClosed = isClosed;
            Order = order;
            IsActive = isActive;
            BirthDate = birthDate;
            PosName = posName;
            ClosedDate = closedDate;
            RegionId = regionId;
            IdentityUserId = identityUserId;
            IdentityRoleId = identityRoleId;
        }

    }
}