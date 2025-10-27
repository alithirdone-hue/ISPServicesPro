using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using Volo.Abp.Domain.Entities;

namespace ISPServicesPro.BankBranches
{
    public abstract class BankBranchUpdateDtoBase : IHasConcurrencyStamp
    {
        [Required]
        public string Name { get; set; } = null!;
        [Required]
        public string Address { get; set; } = null!;
        public int Order { get; set; }
        public bool IsActive { get; set; }
        public Guid BankId { get; set; }

        public string ConcurrencyStamp { get; set; } = null!;
    }
}