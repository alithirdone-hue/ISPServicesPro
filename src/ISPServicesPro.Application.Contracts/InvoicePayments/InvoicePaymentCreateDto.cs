using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace ISPServicesPro.InvoicePayments
{
    public abstract class InvoicePaymentCreateDtoBase
    {
        [Required]
        public string PhoneNumberPaidFor { get; set; } = null!;
        public string? SubscriberMobile { get; set; }
        public double Value { get; set; }
        public string? Notes { get; set; }
        public Guid PersonId { get; set; }
        public Guid MoneyTransactionId { get; set; }
    }
}