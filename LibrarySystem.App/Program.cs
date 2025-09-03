using LibrarySystem.Core;

var library = new InMemoryLibraryService();

void Seed()
{
	var book1 = library.AddBook(new Book { Isbn = "9780140449266", Title = "The Odyssey", Author = "Homer", PublishedYear = -700, TotalCopies = 3 });
	var book2 = library.AddBook(new Book { Isbn = "9780061120084", Title = "To Kill a Mockingbird", Author = "Harper Lee", PublishedYear = 1960, TotalCopies = 2 });
	var alice = library.AddMember(new Member { Name = "Alice", Email = "alice@example.com" });
	var bob = library.AddMember(new Member { Name = "Bob", Email = "bob@example.com" });
}

Seed();

while (true)
{
	Console.WriteLine();
	Console.WriteLine("Library Management");
	Console.WriteLine("1) List books");
	Console.WriteLine("2) Add book");
	Console.WriteLine("3) List members");
	Console.WriteLine("4) Add member");
	Console.WriteLine("5) Borrow book");
	Console.WriteLine("6) Return book");
	Console.WriteLine("7) List loans");
	Console.WriteLine("0) Exit");
	Console.Write("Select: ");
	var choice = Console.ReadLine();
	Console.WriteLine();

	switch (choice)
	{
		case "1":
			ListBooks();
			break;
		case "2":
			AddBook();
			break;
		case "3":
			ListMembers();
			break;
		case "4":
			AddMember();
			break;
		case "5":
			BorrowBook();
			break;
		case "6":
			ReturnBook();
			break;
		case "7":
			ListLoans();
			break;
		case "0":
			return;
		default:
			Console.WriteLine("Invalid choice.");
			break;
	}
}

void ListBooks()
{
	Console.Write("Query (blank for all): ");
	var q = Console.ReadLine();
	var books = library.ListBooks(q);
	if (books.Count == 0)
	{
		Console.WriteLine("No books found.");
		return;
	}
	foreach (var b in books)
	{
		Console.WriteLine($"{b.Id} | {b.Title} by {b.Author} | ISBN {b.Isbn} | {b.AvailableCopies}/{b.TotalCopies} available");
	}
}

void AddBook()
{
	Console.Write("Title: ");
	var title = Console.ReadLine() ?? string.Empty;
	Console.Write("Author: ");
	var author = Console.ReadLine() ?? string.Empty;
	Console.Write("ISBN: ");
	var isbn = Console.ReadLine() ?? string.Empty;
	Console.Write("Published year: ");
	_ = int.TryParse(Console.ReadLine(), out var year);
	Console.Write("Total copies: ");
	_ = int.TryParse(Console.ReadLine(), out var copies);
	var book = new Book { Title = title, Author = author, Isbn = isbn, PublishedYear = year, TotalCopies = copies, AvailableCopies = copies };
	library.AddBook(book);
	Console.WriteLine("Book added.");
}

void ListMembers()
{
	Console.Write("Query (blank for all): ");
	var q = Console.ReadLine();
	var members = library.ListMembers(q);
	if (members.Count == 0)
	{
		Console.WriteLine("No members found.");
		return;
	}
	foreach (var m in members)
	{
		Console.WriteLine($"{m.Id} | {m.Name} | {m.Email} | Joined {m.JoinedAtUtc:yyyy-MM-dd}");
	}
}

void AddMember()
{
	Console.Write("Name: ");
	var name = Console.ReadLine() ?? string.Empty;
	Console.Write("Email: ");
	var email = Console.ReadLine() ?? string.Empty;
	var member = new Member { Name = name, Email = email };
	library.AddMember(member);
	Console.WriteLine("Member added.");
}

void BorrowBook()
{
	Console.Write("Member Id: ");
	if (!Guid.TryParse(Console.ReadLine(), out var memberId)) { Console.WriteLine("Invalid member id."); return; }
	Console.Write("Book Id: ");
	if (!Guid.TryParse(Console.ReadLine(), out var bookId)) { Console.WriteLine("Invalid book id."); return; }
	Console.Write("Loan days (default 14): ");
	if (!int.TryParse(Console.ReadLine(), out var days) || days <= 0) days = 14;
	try
	{
		var loan = library.Borrow(memberId, bookId, TimeSpan.FromDays(days));
		Console.WriteLine($"Loan created: {loan.Id} due {loan.DueAtUtc:yyyy-MM-dd}");
	}
	catch (Exception ex)
	{
		Console.WriteLine($"Error: {ex.Message}");
	}
}

void ReturnBook()
{
	Console.Write("Loan Id: ");
	if (!Guid.TryParse(Console.ReadLine(), out var loanId)) { Console.WriteLine("Invalid loan id."); return; }
	try
	{
		library.Return(loanId);
		Console.WriteLine("Returned.");
	}
	catch (Exception ex)
	{
		Console.WriteLine($"Error: {ex.Message}");
	}
}

void ListLoans()
{
	Console.Write("Include returned? (y/N): ");
	var include = string.Equals(Console.ReadLine(), "y", StringComparison.OrdinalIgnoreCase);
	var loans = library.ListLoans(includeReturned: include);
	if (loans.Count == 0)
	{
		Console.WriteLine("No loans found.");
		return;
	}
	foreach (var l in loans)
	{
		Console.WriteLine($"{l.Id} | Book {l.BookId} | Member {l.MemberId} | Due {l.DueAtUtc:yyyy-MM-dd} | Returned {(l.IsReturned ? l.ReturnedAtUtc?.ToString("yyyy-MM-dd") : "No")}");
	}
}
