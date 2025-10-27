using System;

namespace ISPServicesPro.MoneyTransactions
{
    public abstract class MoneyTransactionExcelDtoBase
    {
        public double Value { get; set; }
        public double CreditBefore { get; set; }
        public double CreditAfter { get; set; }
        public string? Notes { get; set; }
        public bool SmsStatus { get; set; }
        public string? Msg { get; set; }
    }
}