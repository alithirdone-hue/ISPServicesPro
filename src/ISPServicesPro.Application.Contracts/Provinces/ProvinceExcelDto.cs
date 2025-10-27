using System;

namespace ISPServicesPro.Provinces
{
    public abstract class ProvinceExcelDtoBase
    {
        public string Name { get; set; } = null!;
        public int Order { get; set; }
        public bool IsActive { get; set; }
    }
}