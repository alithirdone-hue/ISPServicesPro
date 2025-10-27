using ISPServicesPro.Banks;

using System;
using System.Collections.Generic;

namespace ISPServicesPro.BankBranches
{
    public abstract class BankBranchWithNavigationPropertiesBase
    {
        public BankBranch BankBranch { get; set; } = null!;

        public Bank Bank { get; set; } = null!;
        

        
    }
}