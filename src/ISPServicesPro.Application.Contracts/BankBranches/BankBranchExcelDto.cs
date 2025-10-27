using System;

namespace ISPServicesPro.BankBranches
{
    public abstract class BankBranchExcelDtoBase
    {
        public string Name { get; set; } = null!;
        public string Address { get; set; } = null!;
        public int Order { get; set; }
        public bool IsActive { get; set; }
    }
}