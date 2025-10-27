using ISPServicesPro.Banks;

using System;
using Volo.Abp.Application.Dtos;
using System.Collections.Generic;

namespace ISPServicesPro.BankBranches
{
    public abstract class BankBranchWithNavigationPropertiesDtoBase
    {
        public BankBranchDto BankBranch { get; set; } = null!;

        public BankDto Bank { get; set; } = null!;

    }
}