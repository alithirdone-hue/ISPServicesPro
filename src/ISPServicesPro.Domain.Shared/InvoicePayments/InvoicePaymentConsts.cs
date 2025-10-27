namespace ISPServicesPro.InvoicePayments
{
    public static class InvoicePaymentConsts
    {
        private const string DefaultSorting = "{0}PhoneNumberPaidFor asc";

        public static string GetDefaultSorting(bool withEntityName)
        {
            return string.Format(DefaultSorting, withEntityName ? "InvoicePayment." : string.Empty);
        }

    }
}