namespace LibraryManagement.Models
{
    public class BorrowingDetails
    {
        public Borrowing Borrowing { get; set; } = null!;
        public string MemberName { get; set; } = "";
        public string BookTitle { get; set; } = "";
    }
}
