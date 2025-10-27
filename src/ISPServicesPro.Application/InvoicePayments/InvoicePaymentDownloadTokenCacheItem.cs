using System;

namespace ISPServicesPro.InvoicePayments;

public abstract class InvoicePaymentDownloadTokenCacheItemBase
{
    public string Token { get; set; } = null!;
}