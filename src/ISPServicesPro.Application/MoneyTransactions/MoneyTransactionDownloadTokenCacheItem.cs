using System;

namespace ISPServicesPro.MoneyTransactions;

public abstract class MoneyTransactionDownloadTokenCacheItemBase
{
    public string Token { get; set; } = null!;
}