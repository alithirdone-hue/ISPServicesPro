using System;

namespace ISPServicesPro.Banks;

public abstract class BankDownloadTokenCacheItemBase
{
    public string Token { get; set; } = null!;
}