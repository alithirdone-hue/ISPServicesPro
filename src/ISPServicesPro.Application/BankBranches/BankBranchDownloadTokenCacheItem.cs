using System;

namespace ISPServicesPro.BankBranches;

public abstract class BankBranchDownloadTokenCacheItemBase
{
    public string Token { get; set; } = null!;
}