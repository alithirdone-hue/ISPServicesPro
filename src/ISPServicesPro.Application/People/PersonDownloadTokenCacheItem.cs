using System;

namespace ISPServicesPro.People;

public abstract class PersonDownloadTokenCacheItemBase
{
    public string Token { get; set; } = null!;
}