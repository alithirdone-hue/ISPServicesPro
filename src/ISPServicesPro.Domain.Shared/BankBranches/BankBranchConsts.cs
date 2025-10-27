namespace ISPServicesPro.BankBranches
{
    public static class BankBranchConsts
    {
        private const string DefaultSorting = "{0}Name asc";

        public static string GetDefaultSorting(bool withEntityName)
        {
            return string.Format(DefaultSorting, withEntityName ? "BankBranch." : string.Empty);
        }

    }
}