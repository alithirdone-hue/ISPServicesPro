using Volo.Abp.Application.Dtos;
using System;

namespace ISPServicesPro.BankPayments
{
    public abstract class BankPaymentExcelDownloadDtoBase
    {
        public string DownloadToken { get; set; } = null!;

        public string? FilterText { get; set; }

        public string? SubscriberMobile { get; set; }
        public double? PaymentValueMin { get; set; }
        public double? PaymentValueMax { get; set; }
        public DateTime? PaymentDateMin { get; set; }
        public DateTime? PaymentDateMax { get; set; }
        public string? Notes { get; set; }
        public string? Address { get; set; }
        public string? NotificationNumber { get; set; }
        public Guid? BankBranchId { get; set; }
        public Guid? PersonId { get; set; }

        public BankPaymentExcelDownloadDtoBase()
        {

        }
    }
}