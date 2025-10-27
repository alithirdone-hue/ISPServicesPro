using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace ISPServicesPro.BankBranches
{
    public abstract class BankBranchCreateDtoBase
    {
        [Required]
        public string Name { get; set; } = null!;
        [Required]
        public string Address { get; set; } = null!;
        public int Order { get; set; }
        public bool IsActive { get; set; } = true;
        public Guid BankId { get; set; }
    }
}