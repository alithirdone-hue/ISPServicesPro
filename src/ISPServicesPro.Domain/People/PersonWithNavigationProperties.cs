using ISPServicesPro.Regions;
using Volo.Abp.Identity;
using Volo.Abp.Identity;

using System;
using System.Collections.Generic;

namespace ISPServicesPro.People
{
    public abstract class PersonWithNavigationPropertiesBase
    {
        public Person Person { get; set; } = null!;

        public Region Region { get; set; } = null!;
        public IdentityUser IdentityUser { get; set; } = null!;
        public IdentityRole IdentityRole { get; set; } = null!;
        

        
    }
}