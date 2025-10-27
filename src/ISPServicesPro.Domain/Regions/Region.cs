using ISPServicesPro.Provinces;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;
using JetBrains.Annotations;

using Volo.Abp;

namespace ISPServicesPro.Regions
{
    public abstract class RegionBase : FullAuditedAggregateRoot<Guid>
    {
        [NotNull]
        public virtual string Name { get; set; }

        public virtual int Order { get; set; }

        public virtual bool IsActive { get; set; }
        public Guid ProvinceId { get; set; }

        protected RegionBase()
        {

        }

        public RegionBase(Guid id, Guid provinceId, string name, int order, bool isActive)
        {

            Id = id;
            Check.NotNull(name, nameof(name));
            Name = name;
            Order = order;
            IsActive = isActive;
            ProvinceId = provinceId;
        }

    }
}