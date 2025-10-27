using Volo.Abp.Application.Dtos;
using System;

namespace ISPServicesPro.People
{
    public abstract class PersonExcelDownloadDtoBase
    {
        public string DownloadToken { get; set; } = null!;

        public string? FilterText { get; set; }

        public string? UserName { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? FullNameArabic { get; set; }
        public string? Mobile { get; set; }
        public string? Phone { get; set; }
        public DateOnly? BirthDateMin { get; set; }
        public DateOnly? BirthDateMax { get; set; }
        public int? MinBalanceMin { get; set; }
        public int? MinBalanceMax { get; set; }
        public int? BalanceMin { get; set; }
        public int? BalanceMax { get; set; }
        public string? Address { get; set; }
        public string? PosName { get; set; }
        public bool? IsClosed { get; set; }
        public DateOnly? ClosedDateMin { get; set; }
        public DateOnly? ClosedDateMax { get; set; }
        public int? OrderMin { get; set; }
        public int? OrderMax { get; set; }
        public bool? IsActive { get; set; }
        public Guid? RegionId { get; set; }
        public Guid? IdentityUserId { get; set; }
        public Guid? IdentityRoleId { get; set; }

        public PersonExcelDownloadDtoBase()
        {

        }
    }
}