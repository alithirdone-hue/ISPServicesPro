using System;

namespace ISPServicesPro.FundingMethods
{
    public abstract class FundingMethodExcelDtoBase
    {
        public string Title { get; set; } = null!;
        public int Order { get; set; }
        public bool IsActive { get; set; }
    }
}