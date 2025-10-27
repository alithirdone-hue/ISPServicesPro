using ISPServicesPro.BankBranches;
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

namespace ISPServicesPro.BankPayments
{
    public abstract class BankPaymentBase : FullAuditedAggregateRoot<Guid>
    {
        [CanBeNull]
        public virtual string? SubscriberMobile { get; set; }

        public virtual double PaymentValue { get; set; }

        public virtual DateTime PaymentDate { get; set; }

        [CanBeNull]
        public virtual string? Notes { get; set; }

        [CanBeNull]
        public virtual string? Address { get; set; }

        [CanBeNull]
        public virtual string? NotificationNumber { get; set; }
        public Guid BankBranchId { get; set; }
        public Guid PersonId { get; set; }

        protected BankPaymentBase()
        {

        }

        public BankPaymentBase(Guid id, Guid bankBranchId, Guid personId, double paymentValue, DateTime paymentDate, string? subscriberMobile = null, string? notes = null, string? address = null, string? notificationNumber = null)
        {

            Id = id;
            PaymentValue = paymentValue;
            PaymentDate = paymentDate;
            SubscriberMobile = subscriberMobile;
            Notes = notes;
            Address = address;
            NotificationNumber = notificationNumber;
            BankBranchId = bankBranchId;
            PersonId = personId;
        }

    }
}