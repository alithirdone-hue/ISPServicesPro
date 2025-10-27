using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using Volo.Abp.Domain.Entities;

namespace ISPServicesPro.MoneyTransactions
{
    public abstract class MoneyTransactionUpdateDtoBase : IHasConcurrencyStamp
    {
        public double Value { get; set; }
        public double CreditBefore { get; set; }
        public double CreditAfter { get; set; }
        public string? Notes { get; set; }
        public bool SmsStatus { get; set; }
        public string? Msg { get; set; }
        public Guid FundingMethodId { get; set; }
        public Guid PersonId { get; set; }

        public string ConcurrencyStamp { get; set; } = null!;
    }
}