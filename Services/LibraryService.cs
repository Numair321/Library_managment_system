using System;
using System.Collections.Generic;
using System.Linq;
using LibraryManagement.Models;

namespace LibraryManagement.Services
{
    public class LibraryService
    {
        private readonly List<Book> _books = new();
        private readonly List<Member> _members = new();
        private readonly List<Borrowing> _borrowings = new();

        private int _nextBookId = 1;
        private int _nextMemberNumeric = 1;

        public LibraryService()
        {
            SeedData();
        }

        // Books
        public IEnumerable<Book> GetBooks() => _books.OrderBy(b => b.Id);
        public Book? GetBookById(int id) => _books.FirstOrDefault(b => b.Id == id);

        public string? AddBook(Book book)
        {
            if (_books.Any(b => b.ISBN == book.ISBN))
                return "A book with this ISBN already exists.";

            book.Id = _nextBookId++;
            _books.Add(book);
            return null;
        }

        // Members
        public IEnumerable<Member> GetMembers() => _members.OrderBy(m => m.Id);
        public Member? GetMemberByMemberId(string memberId) => _members.FirstOrDefault(m => m.MemberId == memberId);

        public string? AddMember(Member member)
        {
            if (_members.Any(m => m.Email == member.Email))
                return "A member with this email already exists.";
            if (!string.IsNullOrEmpty(member.MemberId) && _members.Any(m => m.MemberId == member.MemberId))
                return "MemberId already exists.";

            if (string.IsNullOrWhiteSpace(member.MemberId))
                member.MemberId = $"MEM{_nextMemberNumeric:000}";

            member.Id = _nextMemberNumeric++;
            _members.Add(member);
            return null;
        }

        // Borrow / Return
        public string? BorrowBook(string memberId, int bookId)
        {
            var member = GetMemberByMemberId(memberId);
            if (member == null) return "Member not found.";

            var book = GetBookById(bookId);
            if (book == null) return "Book not found.";

            if (book.AvailableCopies <= 0) return "No available copies to borrow.";

            if (_borrowings.Any(b => b.MemberId == memberId && b.BookId == bookId && b.ReturnDate == null))
                return "This member already has this book borrowed.";

            book.AvailableCopies--;
            _borrowings.Add(new Borrowing
            {
                MemberId = memberId,
                BookId = bookId,
                BorrowDate = DateTime.UtcNow
            });

            return null;
        }

        public string? ReturnBook(string memberId, int bookId)
        {
            var borrowing = _borrowings.FirstOrDefault(b => b.MemberId == memberId && b.BookId == bookId && b.ReturnDate == null);
            if (borrowing == null) return "Active borrowing not found.";

            var book = GetBookById(bookId);
            if (book == null) return "Book record missing.";

            borrowing.ReturnDate = DateTime.UtcNow;
            book.AvailableCopies++;
            return null;
        }

        public IEnumerable<BorrowingDetails> GetBorrowingsDetailed()
        {
            return _borrowings
                .OrderByDescending(b => b.BorrowDate)
                .Select(b =>
                {
                    var mem = GetMemberByMemberId(b.MemberId);
                    var book = GetBookById(b.BookId);
                    return new BorrowingDetails
                    {
                        Borrowing = b,
                        MemberName = mem?.Name ?? b.MemberId,
                        BookTitle = book?.Title ?? $"Book #{b.BookId}"
                    };
                });
        }

        // Seed initial data (10 books, 8 members)
        private void SeedData()
        {
            AddBook(new Book { Title = "Clean Code", Author = "Robert C. Martin", ISBN = "9780132350884", PublishedYear = 2008, AvailableCopies = 3 });
            AddBook(new Book { Title = "The Pragmatic Programmer", Author = "Andrew Hunt, David Thomas", ISBN = "9780135957059", PublishedYear = 2019, AvailableCopies = 2 });
            AddBook(new Book { Title = "Design Patterns", Author = "Gamma, Helm, Johnson, Vlissides", ISBN = "9780201633610", PublishedYear = 1994, AvailableCopies = 1 });
            AddBook(new Book { Title = "Refactoring", Author = "Martin Fowler", ISBN = "9780201485677", PublishedYear = 1999, AvailableCopies = 2 });
            AddBook(new Book { Title = "Code Complete", Author = "Steve McConnell", ISBN = "9780735619678", PublishedYear = 2004, AvailableCopies = 2 });
            AddBook(new Book { Title = "Introduction to Algorithms", Author = "Cormen, Leiserson, Rivest, Stein", ISBN = "9780262033848", PublishedYear = 2009, AvailableCopies = 1 });
            AddBook(new Book { Title = "Head First Design Patterns", Author = "Eric Freeman", ISBN = "9780596007126", PublishedYear = 2004, AvailableCopies = 3 });
            AddBook(new Book { Title = "CLR via C#", Author = "Jeffrey Richter", ISBN = "9780735667457", PublishedYear = 2012, AvailableCopies = 1 });
            AddBook(new Book { Title = "C# in Depth", Author = "Jon Skeet", ISBN = "9781617294532", PublishedYear = 2019, AvailableCopies = 2 });
            AddBook(new Book { Title = "ASP.NET Core in Action", Author = "Andrew Lock", ISBN = "9781617294617", PublishedYear = 2018, AvailableCopies = 2 });

            AddMember(new Member { Name = "Alice", Email = "alice@example.com", MemberId = "MEM001" });
            AddMember(new Member { Name = "Bob", Email = "bob@example.com", MemberId = "MEM002" });
            AddMember(new Member { Name = "Carol", Email = "carol@example.com", MemberId = "MEM003" });
            AddMember(new Member { Name = "Dave", Email = "dave@example.com", MemberId = "MEM004" });
            AddMember(new Member { Name = "Eve", Email = "eve@example.com", MemberId = "MEM005" });
            AddMember(new Member { Name = "Frank", Email = "frank@example.com", MemberId = "MEM006" });
            AddMember(new Member { Name = "Grace", Email = "grace@example.com", MemberId = "MEM007" });
            AddMember(new Member { Name = "Heidi", Email = "heidi@example.com", MemberId = "MEM008" });
        }
    }
}
