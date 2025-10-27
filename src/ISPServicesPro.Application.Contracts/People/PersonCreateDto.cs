using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace ISPServicesPro.People
{
    public abstract class PersonCreateDtoBase
    {
        [Required]
        [EmailAddress]
        public string UserName { get; set; } = null!;
        [Required]
        public string FirstName { get; set; } = null!;
        [Required]
        public string LastName { get; set; } = null!;
        [Required]
        public string FullNameArabic { get; set; } = null!;
        [Required]
        public string Mobile { get; set; } = null!;
        [Required]
        public string Phone { get; set; } = null!;
        public DateOnly? BirthDate { get; set; }
        public int MinBalance { get; set; }
        public int Balance { get; set; } = 0;
        [Required]
        public string Address { get; set; } = null!;
        public string? PosName { get; set; }
        public bool IsClosed { get; set; } = false;
        public DateOnly? ClosedDate { get; set; }
        public int Order { get; set; }
        public bool IsActive { get; set; } = true;
        public Guid RegionId { get; set; }
        public Guid IdentityUserId { get; set; }
        public Guid IdentityRoleId { get; set; }
    }
}