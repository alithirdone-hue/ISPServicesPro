using Volo.Abp.Application.Dtos;
using System;

namespace ISPServicesPro.MoneyTransactions
{
    public abstract class MoneyTransactionExcelDownloadDtoBase
    {
        public string DownloadToken { get; set; } = null!;

        public string? FilterText { get; set; }

        public double? ValueMin { get; set; }
        public double? ValueMax { get; set; }
        public double? CreditBeforeMin { get; set; }
        public double? CreditBeforeMax { get; set; }
        public double? CreditAfterMin { get; set; }
        public double? CreditAfterMax { get; set; }
        public string? Notes { get; set; }
        public bool? SmsStatus { get; set; }
        public string? Msg { get; set; }
        public Guid? FundingMethodId { get; set; }
        public Guid? PersonId { get; set; }

        public MoneyTransactionExcelDownloadDtoBase()
        {

        }
    }
}