using System;

namespace ISPServicesPro.FundingMethods;

public abstract class FundingMethodDownloadTokenCacheItemBase
{
    public string Token { get; set; } = null!;
}