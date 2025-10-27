namespace ISPServicesPro.Banks
{
    public static class BankConsts
    {
        private const string DefaultSorting = "{0}Name asc";

        public static string GetDefaultSorting(bool withEntityName)
        {
            return string.Format(DefaultSorting, withEntityName ? "Bank." : string.Empty);
        }

    }
}