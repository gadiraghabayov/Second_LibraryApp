using LibraryApp.Models.Enums;

namespace LibraryApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Book> Books => Set<Book>();
        public DbSet<Author> Authors => Set<Author>();
        public DbSet<Publisher> Publishers => Set<Publisher>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<BookCopy> BookCopies => Set<BookCopy>();
        public DbSet<User> Users => Set<User>();
        public DbSet<Loan> Loans => Set<Loan>();
        public DbSet<Fine> Fines => Set<Fine>();
        public DbSet<Reservation> Reservations => Set<Reservation>();
        public DbSet<Review> Reviews => Set<Review>();
        public DbSet<BookAuthor> BookAuthors => Set<BookAuthor>();
        public DbSet<BookCategory> BookCategories => Set<BookCategory>();


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);


            // Seed Data // 
            // Publishers
            modelBuilder.Entity<Publisher>().HasData(
                new Publisher { Id = 1, Name = "Şərq-Qərb" },
                new Publisher { Id = 2, Name = "Elm və Təhsil" },
                new Publisher { Id = 3, Name = "Apostrof" }
            );

            // Authors
            modelBuilder.Entity<Author>().HasData(
                new Author { Id = 1, FirstName = "Hüseyn", LastName = "Cavid", Bio = "Azərbaycan şairi və dramaturqu, romantizm ədəbi cərəyanının görkəmli nümayəndəsi." },
                new Author { Id = 2, FirstName = "Cəlil", LastName = "Məmmədquluzadə", Bio = "Azərbaycan yazıçısı, dramaturq və publisist, milli mətbuatın banisi." },
                new Author { Id = 3, FirstName = "Məhəmməd Hüseyn", LastName = "Şəhriyar", Bio = "Azərbaycan və fars dillərində yazan görkəmli şair." },
                new Author { Id = 4, FirstName = "Səməd", LastName = "Vurğun", Bio = "Azərbaycan xalq şairi, dramaturq və ictimai xadim." },
                new Author { Id = 5, FirstName = "İlyas", LastName = "Əfəndiyev", Bio = "Azərbaycan yazıçısı və dramaturqu, xalq yazıçısı." }
            );

            // Categories
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Poeziya" },
                new Category { Id = 2, Name = "Dramaturgiya" },
                new Category { Id = 3, Name = "Nəsr" },
                new Category { Id = 4, Name = "Tarixi ədəbiyyat" },
                new Category { Id = 5, Name = "Uşaq ədəbiyyatı" }
            );

            // Books
            modelBuilder.Entity<Book>().HasData(
                 new Book { Id = 1, Title = "Ana", ISBN = "978-9952-20-001-1", PublishedYear = 1920, PublisherId = 1, Description = "Hüseyn Cavidin ən məşhur əsərlərindən biri. Ana obrazı vasitəsilə müharibənin faciəsi təsvir edilir." },
                 new Book { Id = 2, Title = "İblis", ISBN = "978-9952-20-002-8", PublishedYear = 1918, PublisherId = 1, Description = "Romantik üslubda yazılmış fəlsəfi dram. Xeyir və şər arasındakı mübarizəni əks etdirir." },
                 new Book { Id = 3, Title = "Ölülər", ISBN = "978-9952-20-003-5", PublishedYear = 1909, PublisherId = 2, Description = "Cəlil Məmmədquluzadənin şah əsəri. Cəhalət və xurafata qarşı yönəlmiş satirik dram." },
                 new Book { Id = 4, Title = "Anamın kitabı", ISBN = "978-9952-20-004-2", PublishedYear = 1957, PublisherId = 2, Description = "Vətən sevgisi və milli kimlik mövzusunda yazılmış dram əsəri." },
                 new Book { Id = 5, Title = "Vaqif", ISBN = "978-9952-20-005-9", PublishedYear = 1937, PublisherId = 1, Description = "Səməd Vurğunun tarixi dramatik poeması. XVIII əsr Azərbaycan şairi Molla Pənahın həyatına həsr edilib." },
                 new Book { Id = 6, Title = "Heydər Babaya Salam", ISBN = "978-9952-20-006-6", PublishedYear = 1954, PublisherId = 3, Description = "Şəhriyarın Azərbaycan dilində yazdığı məşhur poema. Uşaqlıq xatirələri və vətən həsrəti mövzusundadır." },
                 new Book { Id = 7, Title = "Müsibəti-Fəxrəddin", ISBN = "978-9952-20-007-3", PublishedYear = 1896, PublisherId = 2, Description = "Azərbaycan dramaturgiyasının ilk realist əsərlərindən biri. Cəmiyyətin əxlaqi problemlərini əks etdirir." },
                 new Book { Id = 8, Title = "Xurşidbanu Natəvan", ISBN = "978-9952-20-008-0", PublishedYear = 1960, PublisherId = 1, Description = "İlyas Əfəndiyevin tarixi dramı. Qarabağ xanının qızı Xurşidbanu Natəvanın həyatına həsr edilib." }
            );
         

            // BookAuthors
            modelBuilder.Entity<BookAuthor>().HasData(
                new BookAuthor { BookId = 1, AuthorId = 1 }, // Ana → Hüseyn Cavid
                new BookAuthor { BookId = 2, AuthorId = 1 }, // İblis → Hüseyn Cavid
                new BookAuthor { BookId = 3, AuthorId = 2 }, // Ölülər → C.Məmmədquluzadə
                new BookAuthor { BookId = 4, AuthorId = 2 }, // Anamın kitabı → C.Məmmədquluzadə
                new BookAuthor { BookId = 5, AuthorId = 4 }, // Vaqif → Səməd Vurğun
                new BookAuthor { BookId = 6, AuthorId = 3 }, // Heydər Babaya Salam → Şəhriyar
                new BookAuthor { BookId = 7, AuthorId = 2 }, // Müsibəti-Fəxrəddin → C.Məmmədquluzadə
                new BookAuthor { BookId = 8, AuthorId = 5 }  // Xurşidbanu Natəvan → İlyas Əfəndiyev
            );

            // BookCategories
            modelBuilder.Entity<BookCategory>().HasData(
                new BookCategory { BookId = 1, CategoryId = 1 }, // Ana → Poeziya
                new BookCategory { BookId = 2, CategoryId = 2 }, // İblis → Dramaturgiya
                new BookCategory { BookId = 3, CategoryId = 2 }, // Ölülər → Dramaturgiya
                new BookCategory { BookId = 4, CategoryId = 2 }, // Anamın kitabı → Dramaturgiya
                new BookCategory { BookId = 5, CategoryId = 2 }, // Vaqif → Dramaturgiya
                new BookCategory { BookId = 6, CategoryId = 1 }, // Heydər Babaya Salam → Poeziya
                new BookCategory { BookId = 7, CategoryId = 3 }, // Müsibəti-Fəxrəddin → Nəsr
                new BookCategory { BookId = 8, CategoryId = 4 }  // Xurşidbanu Natəvan → Tarixi ədəbiyyat
            );

            // BookCopies — по 3 экземпляра на каждую книгу
            modelBuilder.Entity<BookCopy>().HasData(
                new BookCopy { Id = 1, BookId = 1, InventoryNumber = "INV-0001", Status = CopyStatus.Available },
                new BookCopy { Id = 2, BookId = 1, InventoryNumber = "INV-0002", Status = CopyStatus.Available },
                new BookCopy { Id = 3, BookId = 1, InventoryNumber = "INV-0003", Status = CopyStatus.Available },
                new BookCopy { Id = 4, BookId = 2, InventoryNumber = "INV-0004", Status = CopyStatus.Available },
                new BookCopy { Id = 5, BookId = 2, InventoryNumber = "INV-0005", Status = CopyStatus.Available },
                new BookCopy { Id = 6, BookId = 2, InventoryNumber = "INV-0006", Status = CopyStatus.Available },
                new BookCopy { Id = 7, BookId = 3, InventoryNumber = "INV-0007", Status = CopyStatus.Available },
                new BookCopy { Id = 8, BookId = 3, InventoryNumber = "INV-0008", Status = CopyStatus.Available },
                new BookCopy { Id = 9, BookId = 3, InventoryNumber = "INV-0009", Status = CopyStatus.Available },
                new BookCopy { Id = 10, BookId = 4, InventoryNumber = "INV-0010", Status = CopyStatus.Available },
                new BookCopy { Id = 11, BookId = 4, InventoryNumber = "INV-0011", Status = CopyStatus.Available },
                new BookCopy { Id = 12, BookId = 4, InventoryNumber = "INV-0012", Status = CopyStatus.Available },
                new BookCopy { Id = 13, BookId = 5, InventoryNumber = "INV-0013", Status = CopyStatus.Available },
                new BookCopy { Id = 14, BookId = 5, InventoryNumber = "INV-0014", Status = CopyStatus.Available },
                new BookCopy { Id = 15, BookId = 5, InventoryNumber = "INV-0015", Status = CopyStatus.Available },
                new BookCopy { Id = 16, BookId = 6, InventoryNumber = "INV-0016", Status = CopyStatus.Available },
                new BookCopy { Id = 17, BookId = 6, InventoryNumber = "INV-0017", Status = CopyStatus.Available },
                new BookCopy { Id = 18, BookId = 6, InventoryNumber = "INV-0018", Status = CopyStatus.Available },
                new BookCopy { Id = 19, BookId = 7, InventoryNumber = "INV-0019", Status = CopyStatus.Available },
                new BookCopy { Id = 20, BookId = 7, InventoryNumber = "INV-0020", Status = CopyStatus.Available },
                new BookCopy { Id = 21, BookId = 7, InventoryNumber = "INV-0021", Status = CopyStatus.Available },
                new BookCopy { Id = 22, BookId = 8, InventoryNumber = "INV-0022", Status = CopyStatus.Available },
                new BookCopy { Id = 23, BookId = 8, InventoryNumber = "INV-0023", Status = CopyStatus.Available },
                new BookCopy { Id = 24, BookId = 8, InventoryNumber = "INV-0024", Status = CopyStatus.Available }
            );

            // Users
            modelBuilder.Entity<User>().HasData(
                 new User { Id = 1, FirstName = "Əli", LastName = "Həsənov", Email = "ali@mail.ru", PasswordHash = "AQAAAAEAACcQAAAAE...", Role = UserRole.Admin, Balance = 0 },
                 new User { Id = 2, FirstName = "Aynur", LastName = "Məmmədova", Email = "aynur@mail.ru", PasswordHash = "AQAAAAEAACcQAAAAE...", Role = UserRole.User, Balance = 0 },
                 new User { Id = 3, FirstName = "Rəşad", LastName = "Əliyev", Email = "rashad@mail.ru", PasswordHash = "AQAAAAEAACcQAAAAE...", Role = UserRole.User, Balance = 2.50m },
                 new User { Id = 4, FirstName = "Nigar", LastName = "Hüseynova", Email = "nigar@mail.ru", PasswordHash = "AQAAAAEAACcQAAAAE...", Role = UserRole.User, Balance = 0 },
                 new User { Id = 5, FirstName = "Tural", LastName = "Quliyev", Email = "tural@mail.ru", PasswordHash = "AQAAAAEAACcQAAAAE...", Role = UserRole.User, Balance = 5.00m }
            );

            // Loans
            modelBuilder.Entity<Loan>().HasData(
                new Loan { Id = 1, UserId = 2, BookCopyId = 1, IssuedAt = new DateTime(2026, 3, 1), DueDate = new DateTime(2026, 3, 15), ReturnedAt = new DateTime(2026, 3, 14), Status = LoanStatus.Returned },
                new Loan { Id = 2, UserId = 3, BookCopyId = 4, IssuedAt = new DateTime(2026, 3, 10), DueDate = new DateTime(2026, 3, 24), ReturnedAt = null, Status = LoanStatus.Overdue },
                new Loan { Id = 3, UserId = 4, BookCopyId = 7, IssuedAt = new DateTime(2026, 4, 1), DueDate = new DateTime(2026, 4, 15), ReturnedAt = null, Status = LoanStatus.Active },
                new Loan { Id = 4, UserId = 5, BookCopyId = 10, IssuedAt = new DateTime(2026, 3, 5), DueDate = new DateTime(2026, 3, 19), ReturnedAt = null, Status = LoanStatus.Overdue },
                new Loan { Id = 5, UserId = 2, BookCopyId = 13, IssuedAt = new DateTime(2026, 4, 10), DueDate = new DateTime(2026, 4, 24), ReturnedAt = null, Status = LoanStatus.Active }
            );

            // Fines — только для просроченных выдач
            modelBuilder.Entity<Fine>().HasData(
                new Fine { Id = 1, UserId = 3, LoanId = 2, Amount = 2.50m, IsPaid = false, CreatedAt = new DateTime(2026, 3, 25) },
                new Fine { Id = 2, UserId = 5, LoanId = 4, Amount = 5.00m, IsPaid = false, CreatedAt = new DateTime(2026, 3, 20) }
            );

            // Reservations
            modelBuilder.Entity<Reservation>().HasData(
                new Reservation { Id = 1, UserId = 2, BookId = 3, ReservedAt = new DateTime(2026, 4, 1), ExpirationDate = new DateTime(2026, 4, 8), Status = ReservationStatus.Expired },
                new Reservation { Id = 2, UserId = 4, BookId = 5, ReservedAt = new DateTime(2026, 4, 15), ExpirationDate = new DateTime(2026, 4, 22), Status = ReservationStatus.Active },
                new Reservation { Id = 3, UserId = 5, BookId = 7, ReservedAt = new DateTime(2026, 4, 20), ExpirationDate = new DateTime(2026, 4, 27), Status = ReservationStatus.Active }
            );

            // Reviews
            modelBuilder.Entity<Review>().HasData(
                new Review { Id = 1, UserId = 2, BookId = 1, Rating = 5, Comment = "Əla əsərdir, mütləq oxuyun!", CreatedAt = new DateTime(2026, 3, 15) },
                new Review { Id = 2, UserId = 3, BookId = 2, Rating = 5, Comment = "Hüseyn Cavidin şah əsəri.", CreatedAt = new DateTime(2026, 3, 25) },
                new Review { Id = 3, UserId = 4, BookId = 3, Rating = 4, Comment = "Çox maraqlı və düşündürücüdür.", CreatedAt = new DateTime(2026, 4, 5) },
                new Review { Id = 4, UserId = 5, BookId = 6, Rating = 5, Comment = "Azərbaycan ədəbiyyatının incisi.", CreatedAt = new DateTime(2026, 4, 10) },
                new Review { Id = 5, UserId = 2, BookId = 5, Rating = 4, Comment = "Səməd Vurğunun ən güclü əsəri.", CreatedAt = new DateTime(2026, 4, 12) }
            );
        }

    }
}
