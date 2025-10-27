using Volo.Abp.Application.Dtos;
using System;

namespace ISPServicesPro.BankBranches
{
    public abstract class BankBranchExcelDownloadDtoBase
    {
        public string DownloadToken { get; set; } = null!;

        public string? FilterText { get; set; }

        public string? Name { get; set; }
        public string? Address { get; set; }
        public int? OrderMin { get; set; }
        public int? OrderMax { get; set; }
        public bool? IsActive { get; set; }
        public Guid? BankId { get; set; }

        public BankBranchExcelDownloadDtoBase()
        {

        }
    }
}