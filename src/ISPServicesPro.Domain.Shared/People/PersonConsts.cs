namespace ISPServicesPro.People
{
    public static class PersonConsts
    {
        private const string DefaultSorting = "{0}UserName asc";

        public static string GetDefaultSorting(bool withEntityName)
        {
            return string.Format(DefaultSorting, withEntityName ? "Person." : string.Empty);
        }

    }
}