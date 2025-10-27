namespace ISPServicesPro.FundingMethods
{
    public static class FundingMethodConsts
    {
        private const string DefaultSorting = "{0}Title asc";

        public static string GetDefaultSorting(bool withEntityName)
        {
            return string.Format(DefaultSorting, withEntityName ? "FundingMethod." : string.Empty);
        }

    }
}