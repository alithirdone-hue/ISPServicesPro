using Volo.Abp.Application.Dtos;
using System;

namespace ISPServicesPro.InvoicePayments
{
    public abstract class InvoicePaymentExcelDownloadDtoBase
    {
        public string DownloadToken { get; set; } = null!;

        public string? FilterText { get; set; }

        public string? PhoneNumberPaidFor { get; set; }
        public string? SubscriberMobile { get; set; }
        public double? ValueMin { get; set; }
        public double? ValueMax { get; set; }
        public string? Notes { get; set; }
        public Guid? PersonId { get; set; }
        public Guid? MoneyTransactionId { get; set; }

        public InvoicePaymentExcelDownloadDtoBase()
        {

        }
    }
}