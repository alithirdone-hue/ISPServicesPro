namespace ISPServicesPro.BankPayments
{
    public static class BankPaymentConsts
    {
        private const string DefaultSorting = "{0}SubscriberMobile asc";

        public static string GetDefaultSorting(bool withEntityName)
        {
            return string.Format(DefaultSorting, withEntityName ? "BankPayment." : string.Empty);
        }

    }
}