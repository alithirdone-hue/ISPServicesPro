namespace ISPServicesPro.MoneyTransactions
{
    public static class MoneyTransactionConsts
    {
        private const string DefaultSorting = "{0}Value asc";

        public static string GetDefaultSorting(bool withEntityName)
        {
            return string.Format(DefaultSorting, withEntityName ? "MoneyTransaction." : string.Empty);
        }

    }
}