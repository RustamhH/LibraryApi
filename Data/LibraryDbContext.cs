using LibraryApi.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Data;

public class LibraryDbContext : DbContext
{
    public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options) { }

    public DbSet<Book> Books => Set<Book>();
    public DbSet<Borrower> Borrowers => Set<Borrower>();
    public DbSet<Loan> Loans => Set<Loan>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Book configuration
        modelBuilder.Entity<Book>(b =>
        {
            b.HasKey(x => x.Id);
            b.Property(x => x.Title).IsRequired().HasMaxLength(200);
            b.Property(x => x.Author).IsRequired().HasMaxLength(150);
            b.Property(x => x.ISBN).IsRequired().HasMaxLength(20);
            b.HasIndex(x => x.ISBN).IsUnique();
            b.Property(x => x.Genre).HasMaxLength(80);
        });

        // Borrower configuration
        modelBuilder.Entity<Borrower>(b =>
        {
            b.HasKey(x => x.Id);
            b.Property(x => x.FullName).IsRequired().HasMaxLength(150);
            b.Property(x => x.Email).IsRequired().HasMaxLength(200);
            b.HasIndex(x => x.Email).IsUnique();
            b.Property(x => x.MembershipNumber).IsRequired().HasMaxLength(20);
            b.HasIndex(x => x.MembershipNumber).IsUnique();
        });

        // Loan configuration
        modelBuilder.Entity<Loan>(l =>
        {
            l.HasKey(x => x.Id);
            l.Property(x => x.Status).HasConversion<string>();

            l.HasOne(x => x.Book)
             .WithMany(b => b.Loans)
             .HasForeignKey(x => x.BookId)
             .OnDelete(DeleteBehavior.Restrict);

            l.HasOne(x => x.Borrower)
             .WithMany(b => b.Loans)
             .HasForeignKey(x => x.BorrowerId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>().HasData(
            new Book { Id = 1, Title = "Clean Code", Author = "Robert C. Martin", ISBN = "978-0132350884", Genre = "Software Engineering", PublishedYear = 2008, TotalCopies = 3, AvailableCopies = 3, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Book { Id = 2, Title = "The Pragmatic Programmer", Author = "David Thomas, Andrew Hunt", ISBN = "978-0135957059", Genre = "Software Engineering", PublishedYear = 2019, TotalCopies = 2, AvailableCopies = 2, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Book { Id = 3, Title = "Design Patterns", Author = "Gang of Four", ISBN = "978-0201633610", Genre = "Software Engineering", PublishedYear = 1994, TotalCopies = 2, AvailableCopies = 1, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Book { Id = 4, Title = "Dune", Author = "Frank Herbert", ISBN = "978-0441013593", Genre = "Sci-Fi", PublishedYear = 1965, TotalCopies = 4, AvailableCopies = 3, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) }
        );

        modelBuilder.Entity<Borrower>().HasData(
            new Borrower { Id = 1, FullName = "Rustam Aliyev", Email = "rustam@example.com", Phone = "+994501234567", MembershipNumber = "LIB-0001", MemberSince = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc), IsActive = true },
            new Borrower { Id = 2, FullName = "Leyla Mammadova", Email = "leyla@example.com", Phone = "+994557654321", MembershipNumber = "LIB-0002", MemberSince = new DateTime(2024, 2, 1, 0, 0, 0, DateTimeKind.Utc), IsActive = true }
        );

        modelBuilder.Entity<Loan>().HasData(
            new Loan
            {
                Id = 1, BookId = 3, BorrowerId = 1,
                BorrowedAt = new DateTime(2025, 3, 1, 0, 0, 0, DateTimeKind.Utc),
                DueDate = new DateTime(2025, 3, 15, 0, 0, 0, DateTimeKind.Utc),
                ReturnedAt = null,
                Status = LoanStatus.Active
            }
        );
    }
}
