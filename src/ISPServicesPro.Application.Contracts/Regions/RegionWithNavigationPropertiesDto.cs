using ISPServicesPro.Provinces;

using System;
using Volo.Abp.Application.Dtos;
using System.Collections.Generic;

namespace ISPServicesPro.Regions
{
    public abstract class RegionWithNavigationPropertiesDtoBase
    {
        public RegionDto Region { get; set; } = null!;

        public ProvinceDto Province { get; set; } = null!;

    }
}