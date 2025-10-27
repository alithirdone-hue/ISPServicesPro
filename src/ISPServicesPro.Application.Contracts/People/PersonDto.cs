using System;
using System.Collections.Generic;

using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Entities;

namespace ISPServicesPro.People
{
    public abstract class PersonDtoBase : FullAuditedEntityDto<Guid>, IHasConcurrencyStamp
    {
        public string UserName { get; set; } = null!;
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string FullNameArabic { get; set; } = null!;
        public string Mobile { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public DateOnly? BirthDate { get; set; }
        public int MinBalance { get; set; }
        public int Balance { get; set; }
        public string Address { get; set; } = null!;
        public string? PosName { get; set; }
        public bool IsClosed { get; set; }
        public DateOnly? ClosedDate { get; set; }
        public int Order { get; set; }
        public bool IsActive { get; set; }
        public Guid RegionId { get; set; }
        public Guid IdentityUserId { get; set; }
        public Guid IdentityRoleId { get; set; }

        public string ConcurrencyStamp { get; set; } = null!;

    }
}