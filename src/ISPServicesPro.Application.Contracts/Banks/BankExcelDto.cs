using System;

namespace ISPServicesPro.Banks
{
    public abstract class BankExcelDtoBase
    {
        public string Name { get; set; } = null!;
        public int Order { get; set; }
        public bool IsActive { get; set; }
    }
}