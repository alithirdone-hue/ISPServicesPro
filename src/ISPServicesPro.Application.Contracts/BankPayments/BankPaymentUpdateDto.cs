using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using Volo.Abp.Domain.Entities;

namespace ISPServicesPro.BankPayments
{
    public abstract class BankPaymentUpdateDtoBase : IHasConcurrencyStamp
    {
        public string? SubscriberMobile { get; set; }
        public double PaymentValue { get; set; }
        public DateTime PaymentDate { get; set; }
        public string? Notes { get; set; }
        public string? Address { get; set; }
        public string? NotificationNumber { get; set; }
        public Guid BankBranchId { get; set; }
        public Guid PersonId { get; set; }

        public string ConcurrencyStamp { get; set; } = null!;
    }
}