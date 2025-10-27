using System;

namespace ISPServicesPro.People
{
    public abstract class PersonExcelDtoBase
    {
        public string UserName { get; set; } = null!;
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string FullNameArabic { get; set; } = null!;
        public string Mobile { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public DateOnly? BirthDate { get; set; }
        public int MinBalance { get; set; }
        public int Balance { get; set; }
        public string Address { get; set; } = null!;
        public string? PosName { get; set; }
        public bool IsClosed { get; set; }
        public DateOnly? ClosedDate { get; set; }
        public int Order { get; set; }
        public bool IsActive { get; set; }
    }
}