using Volo.Abp.Application.Dtos;
using System;

namespace ISPServicesPro.Banks
{
    public abstract class BankExcelDownloadDtoBase
    {
        public string DownloadToken { get; set; } = null!;

        public string? FilterText { get; set; }

        public string? Name { get; set; }
        public int? OrderMin { get; set; }
        public int? OrderMax { get; set; }
        public bool? IsActive { get; set; }

        public BankExcelDownloadDtoBase()
        {

        }
    }
}