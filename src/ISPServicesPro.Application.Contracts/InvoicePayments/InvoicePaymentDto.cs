using System;
using System.Collections.Generic;

using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Entities;

namespace ISPServicesPro.InvoicePayments
{
    public abstract class InvoicePaymentDtoBase : FullAuditedEntityDto<Guid>, IHasConcurrencyStamp
    {
        public string PhoneNumberPaidFor { get; set; } = null!;
        public string? SubscriberMobile { get; set; }
        public double Value { get; set; }
        public string? Notes { get; set; }
        public Guid PersonId { get; set; }
        public Guid MoneyTransactionId { get; set; }

        public string ConcurrencyStamp { get; set; } = null!;

    }
}