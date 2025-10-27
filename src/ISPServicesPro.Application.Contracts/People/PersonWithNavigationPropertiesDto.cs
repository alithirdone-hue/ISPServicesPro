using ISPServicesPro.Regions;
using Volo.Abp.Identity;

using System;
using Volo.Abp.Application.Dtos;
using System.Collections.Generic;

namespace ISPServicesPro.People
{
    public abstract class PersonWithNavigationPropertiesDtoBase
    {
        public PersonDto Person { get; set; } = null!;

        public RegionDto Region { get; set; } = null!;
        public IdentityUserDto IdentityUser { get; set; } = null!;
        public IdentityRoleDto IdentityRole { get; set; } = null!;

    }
}