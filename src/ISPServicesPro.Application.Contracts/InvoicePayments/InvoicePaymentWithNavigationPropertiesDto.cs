using ISPServicesPro.People;
using ISPServicesPro.MoneyTransactions;

using System;
using Volo.Abp.Application.Dtos;
using System.Collections.Generic;

namespace ISPServicesPro.InvoicePayments
{
    public abstract class InvoicePaymentWithNavigationPropertiesDtoBase
    {
        public InvoicePaymentDto InvoicePayment { get; set; } = null!;

        public PersonDto Person { get; set; } = null!;
        public MoneyTransactionDto MoneyTransaction { get; set; } = null!;

    }
}