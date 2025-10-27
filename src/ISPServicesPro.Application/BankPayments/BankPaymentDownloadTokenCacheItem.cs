using System;

namespace ISPServicesPro.BankPayments;

public abstract class BankPaymentDownloadTokenCacheItemBase
{
    public string Token { get; set; } = null!;
}