using ISPServicesPro.FundingMethods;
using ISPServicesPro.People;

using System;
using System.Collections.Generic;

namespace ISPServicesPro.MoneyTransactions
{
    public abstract class MoneyTransactionWithNavigationPropertiesBase
    {
        public MoneyTransaction MoneyTransaction { get; set; } = null!;

        public FundingMethod FundingMethod { get; set; } = null!;
        public Person Person { get; set; } = null!;
        

        
    }
}