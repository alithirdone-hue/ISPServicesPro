using ISPServicesPro.FundingMethods;
using ISPServicesPro.People;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;
using JetBrains.Annotations;

using Volo.Abp;

namespace ISPServicesPro.MoneyTransactions
{
    public abstract class MoneyTransactionBase : FullAuditedAggregateRoot<Guid>
    {
        public virtual double Value { get; set; }

        public virtual double CreditBefore { get; set; }

        public virtual double CreditAfter { get; set; }

        [CanBeNull]
        public virtual string? Notes { get; set; }

        public virtual bool SmsStatus { get; set; }

        [CanBeNull]
        public virtual string? Msg { get; set; }
        public Guid FundingMethodId { get; set; }
        public Guid PersonId { get; set; }

        protected MoneyTransactionBase()
        {

        }

        public MoneyTransactionBase(Guid id, Guid fundingMethodId, Guid personId, double value, double creditBefore, double creditAfter, bool smsStatus, string? notes = null, string? msg = null)
        {

            Id = id;
            Value = value;
            CreditBefore = creditBefore;
            CreditAfter = creditAfter;
            SmsStatus = smsStatus;
            Notes = notes;
            Msg = msg;
            FundingMethodId = fundingMethodId;
            PersonId = personId;
        }

    }
}