namespace LibrarySystem.Core;

public interface ILibraryService
{
	Book AddBook(Book book);
	Member AddMember(Member member);
	IReadOnlyList<Book> ListBooks(string? query = null);
	IReadOnlyList<Member> ListMembers(string? query = null);
	Loan Borrow(Guid memberId, Guid bookId, TimeSpan loanPeriod);
	void Return(Guid loanId);
	IReadOnlyList<Loan> ListLoans(bool includeReturned = true);
}

public class InMemoryLibraryService : ILibraryService
{
	private readonly Dictionary<Guid, Book> _books = new();
	private readonly Dictionary<Guid, Member> _members = new();
	private readonly Dictionary<Guid, Loan> _loans = new();

	public Book AddBook(Book book)
	{
		if (book.TotalCopies < 0) throw new ArgumentOutOfRangeException(nameof(book.TotalCopies));
		if (book.AvailableCopies == 0) book.AvailableCopies = book.TotalCopies;
		_books[book.Id] = book;
		return book;
	}

	public Member AddMember(Member member)
	{
		_members[member.Id] = member;
		return member;
	}

	public IReadOnlyList<Book> ListBooks(string? query = null)
	{
		IEnumerable<Book> values = _books.Values;
		if (!string.IsNullOrWhiteSpace(query))
		{
			var q = query.Trim();
			values = values.Where(b => b.Title.Contains(q, StringComparison.OrdinalIgnoreCase)
				|| b.Author.Contains(q, StringComparison.OrdinalIgnoreCase)
				|| b.Isbn.Contains(q, StringComparison.OrdinalIgnoreCase));
		}
		return values.OrderBy(b => b.Title).ToList();
	}

	public IReadOnlyList<Member> ListMembers(string? query = null)
	{
		IEnumerable<Member> values = _members.Values;
		if (!string.IsNullOrWhiteSpace(query))
		{
			var q = query.Trim();
			values = values.Where(m => m.Name.Contains(q, StringComparison.OrdinalIgnoreCase)
				|| m.Email.Contains(q, StringComparison.OrdinalIgnoreCase));
		}
		return values.OrderBy(m => m.Name).ToList();
	}

	public Loan Borrow(Guid memberId, Guid bookId, TimeSpan loanPeriod)
	{
		if (!_members.ContainsKey(memberId)) throw new KeyNotFoundException("Member not found");
		if (!_books.TryGetValue(bookId, out var book)) throw new KeyNotFoundException("Book not found");
		if (book.AvailableCopies <= 0) throw new InvalidOperationException("No copies available");

		book.AvailableCopies -= 1;
		var loan = new Loan
		{
			BookId = bookId,
			MemberId = memberId,
			DueAtUtc = DateTime.UtcNow.Add(loanPeriod)
		};
		_loans[loan.Id] = loan;
		return loan;
	}

	public void Return(Guid loanId)
	{
		if (!_loans.TryGetValue(loanId, out var loan)) throw new KeyNotFoundException("Loan not found");
		if (loan.IsReturned) return;
		loan.ReturnedAtUtc = DateTime.UtcNow;
		if (_books.TryGetValue(loan.BookId, out var book))
		{
			book.AvailableCopies += 1;
		}
	}

	public IReadOnlyList<Loan> ListLoans(bool includeReturned = true)
	{
		IEnumerable<Loan> values = _loans.Values;
		if (!includeReturned)
		{
			values = values.Where(l => !l.IsReturned);
		}
		return values.OrderByDescending(l => l.BorrowedAtUtc).ToList();
	}
}
public class Book
{
	public Guid Id { get; set; } = Guid.NewGuid();
	public string Isbn { get; set; } = string.Empty;
	public string Title { get; set; } = string.Empty;
	public string Author { get; set; } = string.Empty;
	public int PublishedYear { get; set; }
	public int TotalCopies { get; set; }
	public int AvailableCopies { get; set; }
}

public class Member
{
	public Guid Id { get; set; } = Guid.NewGuid();
	public string Name { get; set; } = string.Empty;
	public string Email { get; set; } = string.Empty;
	public DateTime JoinedAtUtc { get; set; } = DateTime.UtcNow;
}

public class Loan
{
	public Guid Id { get; set; } = Guid.NewGuid();
	public Guid BookId { get; set; }
	public Guid MemberId { get; set; }
	public DateTime BorrowedAtUtc { get; set; } = DateTime.UtcNow;
	public DateTime DueAtUtc { get; set; }
	public DateTime? ReturnedAtUtc { get; set; }

	public bool IsReturned => ReturnedAtUtc.HasValue;
}
