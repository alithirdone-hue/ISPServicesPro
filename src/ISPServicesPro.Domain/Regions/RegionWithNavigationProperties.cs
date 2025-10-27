using ISPServicesPro.Provinces;

using System;
using System.Collections.Generic;

namespace ISPServicesPro.Regions
{
    public abstract class RegionWithNavigationPropertiesBase
    {
        public Region Region { get; set; } = null!;

        public Province Province { get; set; } = null!;
        

        
    }
}