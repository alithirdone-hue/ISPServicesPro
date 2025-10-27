using System;

namespace ISPServicesPro.InvoicePayments
{
    public abstract class InvoicePaymentExcelDtoBase
    {
        public string PhoneNumberPaidFor { get; set; } = null!;
        public string? SubscriberMobile { get; set; }
        public double Value { get; set; }
        public string? Notes { get; set; }
    }
}