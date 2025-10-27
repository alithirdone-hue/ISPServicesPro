using ISPServicesPro.BankBranches;
using ISPServicesPro.People;

using System;
using Volo.Abp.Application.Dtos;
using System.Collections.Generic;

namespace ISPServicesPro.BankPayments
{
    public abstract class BankPaymentWithNavigationPropertiesDtoBase
    {
        public BankPaymentDto BankPayment { get; set; } = null!;

        public BankBranchDto BankBranch { get; set; } = null!;
        public PersonDto Person { get; set; } = null!;

    }
}