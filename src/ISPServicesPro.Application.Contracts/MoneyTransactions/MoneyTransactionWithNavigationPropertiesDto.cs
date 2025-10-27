using ISPServicesPro.FundingMethods;
using ISPServicesPro.People;

using System;
using Volo.Abp.Application.Dtos;
using System.Collections.Generic;

namespace ISPServicesPro.MoneyTransactions
{
    public abstract class MoneyTransactionWithNavigationPropertiesDtoBase
    {
        public MoneyTransactionDto MoneyTransaction { get; set; } = null!;

        public FundingMethodDto FundingMethod { get; set; } = null!;
        public PersonDto Person { get; set; } = null!;

    }
}