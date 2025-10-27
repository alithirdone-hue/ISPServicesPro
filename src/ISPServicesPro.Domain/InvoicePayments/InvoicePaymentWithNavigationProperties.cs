using ISPServicesPro.People;
using ISPServicesPro.MoneyTransactions;

using System;
using System.Collections.Generic;

namespace ISPServicesPro.InvoicePayments
{
    public abstract class InvoicePaymentWithNavigationPropertiesBase
    {
        public InvoicePayment InvoicePayment { get; set; } = null!;

        public Person Person { get; set; } = null!;
        public MoneyTransaction MoneyTransaction { get; set; } = null!;
        

        
    }
}