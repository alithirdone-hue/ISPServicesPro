using ISPServicesPro.BankBranches;
using ISPServicesPro.People;

using System;
using System.Collections.Generic;

namespace ISPServicesPro.BankPayments
{
    public abstract class BankPaymentWithNavigationPropertiesBase
    {
        public BankPayment BankPayment { get; set; } = null!;

        public BankBranch BankBranch { get; set; } = null!;
        public Person Person { get; set; } = null!;
        

        
    }
}