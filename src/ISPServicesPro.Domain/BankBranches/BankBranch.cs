using ISPServicesPro.Banks;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;
using JetBrains.Annotations;

using Volo.Abp;

namespace ISPServicesPro.BankBranches
{
    public abstract class BankBranchBase : FullAuditedAggregateRoot<Guid>
    {
        [NotNull]
        public virtual string Name { get; set; }

        [NotNull]
        public virtual string Address { get; set; }

        public virtual int Order { get; set; }

        public virtual bool IsActive { get; set; }
        public Guid BankId { get; set; }

        protected BankBranchBase()
        {

        }

        public BankBranchBase(Guid id, Guid bankId, string name, string address, int order, bool isActive)
        {

            Id = id;
            Check.NotNull(name, nameof(name));
            Check.NotNull(address, nameof(address));
            Name = name;
            Address = address;
            Order = order;
            IsActive = isActive;
            BankId = bankId;
        }

    }
}