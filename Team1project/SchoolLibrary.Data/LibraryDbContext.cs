using Microsoft.EntityFrameworkCore;
using SchoolLibrary.Data.Models;

namespace SchoolLibrary.Data;

public class LibraryDbContext : DbContext
{
    public LibraryDbContext(DbContextOptions<LibraryDbContext> options)
        : base(options)
    {
    }

    public DbSet<Genre> Genres { get; set; }
    public DbSet<Book> Books { get; set; }
    public DbSet<Reader> Readers { get; set; }
    public DbSet<Loan> Loans { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Genre
        modelBuilder.Entity<Genre>()
            .Property(g => g.Name)
            .IsRequired()
            .HasMaxLength(50);

        modelBuilder.Entity<Genre>()
            .HasIndex(g => g.Name)
            .IsUnique();

        // Book
        modelBuilder.Entity<Book>()
            .Property(b => b.Title)
            .IsRequired()
            .HasMaxLength(200);

        modelBuilder.Entity<Book>()
            .Property(b => b.Author)
            .IsRequired()
            .HasMaxLength(100);

        modelBuilder.Entity<Book>()
            .ToTable(t => t.HasCheckConstraint(
                "CK_Book_TotalCopies",
                "[TotalCopies] >= 1"));

        // Genre - Book relationship
        modelBuilder.Entity<Book>()
            .HasOne(b => b.Genre)
            .WithMany(g => g.Books)
            .HasForeignKey(b => b.GenreId)
            .OnDelete(DeleteBehavior.Restrict);

        // Reader
        modelBuilder.Entity<Reader>()
            .Property(r => r.FirstName)
            .IsRequired()
            .HasMaxLength(50);

        modelBuilder.Entity<Reader>()
            .Property(r => r.LastName)
            .IsRequired()
            .HasMaxLength(50);

        modelBuilder.Entity<Reader>()
            .Property(r => r.Grade)
            .IsRequired()
            .HasMaxLength(5);

        modelBuilder.Entity<Reader>()
            .Property(r => r.Email)
            .IsRequired(false)
            .HasMaxLength(256);

        modelBuilder.Entity<Reader>()
            .Ignore(r => r.FullName);

        // Loan
        modelBuilder.Entity<Loan>()
            .ToTable(t => t.HasCheckConstraint(
                "CK_Loan_DueDate",
                "[DueDate] >= [LoanDate]"));

        // Book - Loan relationship
        modelBuilder.Entity<Loan>()
            .HasOne(l => l.Book)
            .WithMany(b => b.Loans)
            .HasForeignKey(l => l.BookId);

        // Reader - Loan relationship
        modelBuilder.Entity<Loan>()
            .HasOne(l => l.Reader)
            .WithMany(r => r.Loans)
            .HasForeignKey(l => l.ReaderId);

        // Initial genres
        modelBuilder.Entity<Genre>().HasData(
            new Genre { Id = 1, Name = "Научна фантастика" },
            new Genre { Id = 2, Name = "Фентъзи" },
            new Genre { Id = 3, Name = "Класика" },
            new Genre { Id = 4, Name = "Приключенски" }
        );

        // Initial books
        modelBuilder.Entity<Book>().HasData(
            new Book
            {
                Id = 1, Title = "451 градуса по Фаренхайт",
                Author = "Рей Бредбъри", Year = 1953,
                TotalCopies = 3, GenreId = 1
            },
            new Book
            {
                Id = 2, Title = "Марсиански хроники",
                Author = "Рей Бредбъри", Year = 1950,
                TotalCopies = 1, GenreId = 1
            },
            new Book
            {
                Id = 3, Title = "Хобит",
                Author = "Дж. Р. Р. Толкин", Year = 1937,
                TotalCopies = 4, GenreId = 2
            },
            new Book
            {
                Id = 4, Title = "Властелинът на пръстените",
                Author = "Дж. Р. Р. Толкин", Year = 1954,
                TotalCopies = 2, GenreId = 2
            },
            new Book
            {
                Id = 5, Title = "Под игото",
                Author = "Иван Вазов", Year = 1894,
                TotalCopies = 5, GenreId = 3
            },
            new Book
            {
                Id = 6, Title = "Железният светилник",
                Author = "Димитър Талев", Year = 1952,
                TotalCopies = 3, GenreId = 3
            },
            new Book
            {
                Id = 7, Title = "1984",
                Author = "Джордж Оруел", Year = 1949,
                TotalCopies = 2, GenreId = 1
            },
            new Book
            {
                Id = 8, Title = "Робинзон Крузо",
                Author = "Даниел Дефо", Year = 1719,
                TotalCopies = 3, GenreId = 4
            },
            new Book
            {
                Id = 9, Title = "Островът на съкровищата",
                Author = "Робърт Луис Стивънсън", Year = 1883,
                TotalCopies = 2, GenreId = 4
            },
            new Book
            {
                Id = 10, Title = "Тримата мускетари",
                Author = "Александър Дюма", Year = 1844,
                TotalCopies = 4, GenreId = 4
            }
        );

        // Initial readers
        modelBuilder.Entity<Reader>().HasData(
            new Reader
            {
                Id = 1, FirstName = "Иван",
                LastName = "Иванов", Grade = "11А"
            },
            new Reader
            {
                Id = 2, FirstName = "Мария",
                LastName = "Петрова", Grade = "11Б"
            },
            new Reader
            {
                Id = 3, FirstName = "Георги",
                LastName = "Димитров", Grade = "10А"
            },
            new Reader
            {
                Id = 4, FirstName = "Анна",
                LastName = "Георгиева", Grade = "12А"
            },
            new Reader
            {
                Id = 5, FirstName = "Николай",
                LastName = "Стоянов", Grade = "10Б"
            }
        );

        // Initial loans
        modelBuilder.Entity<Loan>().HasData(
            // Active loan
            new Loan
            {
                Id = 1, BookId = 1, ReaderId = 1,
                LoanDate = new DateTime(2026, 12, 1),
                DueDate = new DateTime(2027, 1, 31),
                ReturnDate = null
            },

            // Overdue loan
            new Loan
            {
                Id = 2, BookId = 2, ReaderId = 2,
                LoanDate = new DateTime(2026, 11, 1),
                DueDate = new DateTime(2026, 11, 15),
                ReturnDate = null
            },

            // Returned loan
            new Loan
            {
                Id = 3, BookId = 3, ReaderId = 3,
                LoanDate = new DateTime(2026, 11, 1),
                DueDate = new DateTime(2026, 11, 15),
                ReturnDate = new DateTime(2026, 11, 10)
            }
        );
    }
}