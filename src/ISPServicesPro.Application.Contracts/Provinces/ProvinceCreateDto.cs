using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace ISPServicesPro.Provinces
{
    public abstract class ProvinceCreateDtoBase
    {
        [Required]
        public string Name { get; set; } = null!;
        public int Order { get; set; }
        public bool IsActive { get; set; } = true;
    }
}