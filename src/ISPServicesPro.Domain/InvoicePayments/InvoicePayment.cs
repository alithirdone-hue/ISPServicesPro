using ISPServicesPro.People;
using ISPServicesPro.MoneyTransactions;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;
using JetBrains.Annotations;

using Volo.Abp;

namespace ISPServicesPro.InvoicePayments
{
    public abstract class InvoicePaymentBase : FullAuditedAggregateRoot<Guid>
    {
        [NotNull]
        public virtual string PhoneNumberPaidFor { get; set; }

        [CanBeNull]
        public virtual string? SubscriberMobile { get; set; }

        public virtual double Value { get; set; }

        [CanBeNull]
        public virtual string? Notes { get; set; }
        public Guid PersonId { get; set; }
        public Guid MoneyTransactionId { get; set; }

        protected InvoicePaymentBase()
        {

        }

        public InvoicePaymentBase(Guid id, Guid personId, Guid moneyTransactionId, string phoneNumberPaidFor, double value, string? subscriberMobile = null, string? notes = null)
        {

            Id = id;
            Check.NotNull(phoneNumberPaidFor, nameof(phoneNumberPaidFor));
            PhoneNumberPaidFor = phoneNumberPaidFor;
            Value = value;
            SubscriberMobile = subscriberMobile;
            Notes = notes;
            PersonId = personId;
            MoneyTransactionId = moneyTransactionId;
        }

    }
}