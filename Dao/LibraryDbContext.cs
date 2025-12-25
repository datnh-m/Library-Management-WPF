using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Project_Prn212.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_Prn212.Dao
{
    class LibraryDbContext : DbContext
    {
        public DbSet<Book> Books { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Loan> Loans { get; set; }
        public DbSet<LibraryBranch> LibraryBranches { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Reservation> Reservations { get; set; }

        public DbSet<UserLogin> UserLogins { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory()).
                AddJsonFile("appsettings.json", true, true)
                .Build();
            optionsBuilder.UseSqlServer(configuration.GetConnectionString("MyDB"));
            //optionsBuilder.UseSqlServer("Server=(local);Database=QLthuvien;Uid=dat;Pwd=123456;TrustServerCertificate=true;Integrated Security=true");
        }

        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    base.OnModelCreating(modelBuilder);
        //    modelBuilder.Entity<Book>(entity =>
        //    {
        //        entity.Property(Book => Book.BookId).UseIdentityColumn();

        //        entity.HasData(
        //                new Book { Title = "C# Programming", Author = "John Smith", ISBN = "978-0134177410", PublishedYear = 2020, CategoryId = 1 },
        //                new Book { Title = "The Great Gatsby", Author = "F. Scott Fitzgerald", ISBN = "978-0743273565", PublishedYear = 1925, CategoryId = 2 },
        //                new Book { Title = "World War II: A History", Author = "John Keegan", ISBN = "978-0143035732", PublishedYear = 1997, CategoryId = 3 },
        //                new Book { Title = "Cosmos", Author = "Carl Sagan", ISBN = "978-0345539434", PublishedYear = 1980, CategoryId = 4 },
        //                new Book { Title = "The 7 Habits of Highly Effective People", Author = "Stephen R. Covey", ISBN = "978-1982137274", PublishedYear = 1989, CategoryId = 5 },
        //                new Book { Title = "Steve Jobs", Author = "Walter Isaacson", ISBN = "978-1451648546", PublishedYear = 2011, CategoryId = 6 }
        //    );
        //    });


        //    modelBuilder.Entity<Category>(entity =>
        //    {
        //        entity.Property(book => book.CategoryId).UseIdentityColumn();
        //        entity.HasData(
        //                new Category { CategoryName = "Programming" },
        //                new Category { CategoryName = "Fiction" },
        //                new Category { CategoryName = "History" },
        //                new Category { CategoryName = "Science" },
        //                new Category { CategoryName = "Self-Help" },
        //                new Category { CategoryName = "Biography" }
        //            );
        //    });


        //    modelBuilder.Entity<Customer>(entity =>
        //    {
        //        entity.Property(Customer => Customer.CustomerId).UseIdentityColumn();
        //        entity.HasData(
        //                new Customer { FirstName = "John", LastName = "Doe", Email = "john.doe@email.com", Phone = "1234567890" },
        //                new Customer { FirstName = "Jane", LastName = "Smith", Email = "jane.smith@email.com", Phone = "9876543210" },
        //                new Customer { FirstName = "Michael", LastName = "Johnson", Email = "michael.johnson@email.com", Phone = "5555555555" },
        //                new Customer { FirstName = "Emily", LastName = "Davis", Email = "emily.davis@email.com", Phone = "1111111111" },
        //                new Customer { FirstName = "David", LastName = "Wilson", Email = "david.wilson@email.com", Phone = "9999999999" },
        //                new Customer { FirstName = "Sarah", LastName = "Martinez", Email = "sarah.martinez@email.com", Phone = "4444444444" }

        //            );
        //    });


        //    modelBuilder.Entity<LibraryBranch>(entity =>
        //    {
        //        entity.Property(LibraryBranch => LibraryBranch.BranchId).UseIdentityColumn();

        //        entity.HasData(
        //                new LibraryBranch { BranchName = "Main Library", Address = "123 Main St", Phone = "555-1234" },
        //                new LibraryBranch { BranchName = "Downtown Branch", Address = "456 Elm St", Phone = "555-5678" },
        //                new LibraryBranch { BranchName = "Westside Branch", Address = "789 Oak St", Phone = "555-9012" },
        //                new LibraryBranch { BranchName = "Eastside Branch", Address = "321 Pine St", Phone = "555-3456" },
        //                new LibraryBranch { BranchName = "Northside Branch", Address = "654 Maple St", Phone = "555-7890" },
        //                new LibraryBranch { BranchName = "Southside Branch", Address = "987 Birch St", Phone = "555-2345" }

        //            );
        //    });

        //    modelBuilder.Entity<Loan>(entity =>
        //    {
        //        entity.Property(Loan => Loan.BookId).UseIdentityColumn();

        //        entity.HasData(
        //                new Loan { CustomerId = 1, BookId = 1, LoanDate = DateTime.Now, ReturnDate = DateTime.Now.AddDays(14) },
        //                new Loan { CustomerId = 2, BookId = 2, LoanDate = DateTime.Now, ReturnDate = DateTime.Now.AddDays(10) },
        //                new Loan { CustomerId = 3, BookId = 3, LoanDate = DateTime.Now, ReturnDate = DateTime.Now.AddDays(12) },
        //                new Loan { CustomerId = 4, BookId = 4, LoanDate = DateTime.Now, ReturnDate = DateTime.Now.AddDays(15) },
        //                new Loan { CustomerId = 5, BookId = 5, LoanDate = DateTime.Now, ReturnDate = DateTime.Now.AddDays(11) },
        //                new Loan { CustomerId = 6, BookId = 6, LoanDate = DateTime.Now, ReturnDate = DateTime.Now.AddDays(13) }
        //         );
        //    });

        //    modelBuilder.Entity<Reservation>(entity =>
        //    {
        //        entity.Property(Reservation => Reservation.ReservationId).UseIdentityColumn();

        //        entity.HasData(
        //                new Reservation { CustomerId = 1, BookId = 2, ReservationDate = DateTime.Now, PickupDate = DateTime.Now.AddDays(2) },
        //                new Reservation { CustomerId = 2, BookId = 3, ReservationDate = DateTime.Now, PickupDate = DateTime.Now.AddDays(1) },
        //                new Reservation { CustomerId = 3, BookId = 4, ReservationDate = DateTime.Now, PickupDate = DateTime.Now.AddDays(3) },
        //                new Reservation { CustomerId = 4, BookId = 5, ReservationDate = DateTime.Now, PickupDate = DateTime.Now.AddDays(4) },
        //                new Reservation { CustomerId = 5, BookId = 6, ReservationDate = DateTime.Now, PickupDate = DateTime.Now.AddDays(5) },
        //                new Reservation { CustomerId = 6, BookId = 1, ReservationDate = DateTime.Now, PickupDate = DateTime.Now.AddDays(6) }
        //       );
        //    });
        //}

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Book>(entity =>
            {
                entity.Property(e => e.BookId).UseIdentityColumn();
                entity.Property(e => e.Title).IsRequired(); // Title là bắt buộc nhập
            });

            modelBuilder.Entity<Category>(entity =>
            {
                entity.Property(e => e.CategoryId).UseIdentityColumn();
                entity.Property(e => e.CategoryName).IsRequired(); // CategoryName là bắt buộc nhập
            });

            modelBuilder.Entity<Customer>(entity =>
            {
                entity.Property(e => e.CustomerId).UseIdentityColumn();
                entity.Property(e => e.FirstName).IsRequired(); // FirstName là bắt buộc nhập
                entity.Property(e => e.LastName).IsRequired(); // LastName là bắt buộc nhập
                entity.Property(e => e.Email).IsRequired(); // Email là bắt buộc nhập
            });

            modelBuilder.Entity<LibraryBranch>(entity =>
            {
                entity.HasKey(e => e.BranchId);
                entity.Property(e => e.BranchId).UseIdentityColumn();
                entity.Property(e => e.BranchName).IsRequired(); // BranchName là bắt buộc nhập
                entity.Property(e => e.Address).IsRequired(); // Address là bắt buộc nhập
                entity.Property(e => e.Phone).IsRequired(); // Phone là bắt buộc nhập
            });

            modelBuilder.Entity<Loan>(entity =>
            {
                entity.HasKey(e => e.LoanId);
                entity.Property(e => e.LoanId).UseIdentityColumn();
                entity.Property(e => e.LoanDate).IsRequired(); // LoanDate là bắt buộc nhập
                entity.Property(e => e.ReturnDate).IsRequired(); // ReturnDate là bắt buộc nhập
            });

            modelBuilder.Entity<Reservation>(entity =>
            {
                entity.Property(e => e.ReservationId).UseIdentityColumn();
                entity.Property(e => e.ReservationDate).IsRequired(); // ReservationDate là bắt buộc nhập
                entity.Property(e => e.PickupDate).IsRequired(); // PickupDate là bắt buộc nhập
            });

            // Thêm dữ liệu mẫu
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "Programming" },
                new Category { CategoryId = 2, CategoryName = "Fiction" },
                new Category { CategoryId = 3, CategoryName = "History" },
                new Category { CategoryId = 4, CategoryName = "Science" },
                new Category { CategoryId = 5, CategoryName = "Self-Help" },
                new Category { CategoryId = 6, CategoryName = "Biography" }
            );

            modelBuilder.Entity<Customer>().HasData(
                new Customer { CustomerId = 1, FirstName = "John", LastName = "Doe", Email = "john.doe@email.com", Phone = "1234567890" },
                new Customer { CustomerId = 2, FirstName = "Jane", LastName = "Smith", Email = "jane.smith@email.com", Phone = "9876543210" },
                new Customer { CustomerId = 3, FirstName = "Michael", LastName = "Johnson", Email = "michael.johnson@email.com", Phone = "5555555555" },
                new Customer { CustomerId = 4, FirstName = "Emily", LastName = "Davis", Email = "emily.davis@email.com", Phone = "1111111111" },
                new Customer { CustomerId = 5, FirstName = "David", LastName = "Wilson", Email = "david.wilson@email.com", Phone = "9999999999" },
                new Customer { CustomerId = 6, FirstName = "Sarah", LastName = "Martinez", Email = "sarah.martinez@email.com", Phone = "4444444444" }
            );

            modelBuilder.Entity<Book>().HasData(
        new Book { BookId = 1, Title = "C# Programming", Author = "John Smith", ISBN = "978-0134177410", PublishedYear = 2020, CategoryId = 1, Img = "img/1.jpg" },
        new Book { BookId = 2, Title = "The Great Gatsby", Author = "F. Scott Fitzgerald", ISBN = "978-0743273565", PublishedYear = 1925, CategoryId = 2, Img = "img/2.jpg" },
        new Book { BookId = 3, Title = "World War II: A History", Author = "John Keegan", ISBN = "978-0143035732", PublishedYear = 1997, CategoryId = 3, Img = "img/3.jpg" },
        new Book { BookId = 4, Title = "Cosmos", Author = "Carl Sagan", ISBN = "978-0345539434", PublishedYear = 1980, CategoryId = 4, Img = "img/4.jpg" },
        new Book { BookId = 5, Title = "The 7 Habits of Highly Effective People", Author = "Stephen R. Covey", ISBN = "978-1982137274", PublishedYear = 1989, CategoryId = 5, Img = "img/5.jpg" },
        new Book { BookId = 6, Title = "Steve Jobs", Author = "Walter Isaacson", ISBN = "978-1451648546", PublishedYear = 2011, CategoryId = 6, Img = "img/6.jpg" }
    );

            modelBuilder.Entity<LibraryBranch>().HasData(
                new LibraryBranch { BranchId = 1, BranchName = "Main Library", Address = "123 Main St", Phone = "555-1234" },
                new LibraryBranch { BranchId = 2, BranchName = "Downtown Branch", Address = "456 Elm St", Phone = "555-5678" },
                new LibraryBranch { BranchId = 3, BranchName = "Westside Branch", Address = "789 Oak St", Phone = "555-9012" },
                new LibraryBranch { BranchId = 4, BranchName = "Eastside Branch", Address = "321 Pine St", Phone = "555-3456" },
                new LibraryBranch { BranchId = 5, BranchName = "Northside Branch", Address = "654 Maple St", Phone = "555-7890" },
                new LibraryBranch { BranchId = 6, BranchName = "Southside Branch", Address = "987 Birch St", Phone = "555-2345" }
            );

            modelBuilder.Entity<Loan>().HasData(
                new Loan { LoanId = 1, CustomerId = 1, BookId = 1, LoanDate = DateTime.Now, ReturnDate = DateTime.Now.AddDays(14) },
                new Loan { LoanId = 2, CustomerId = 2, BookId = 2, LoanDate = DateTime.Now, ReturnDate = DateTime.Now.AddDays(10) },
                new Loan { LoanId = 3, CustomerId = 3, BookId = 3, LoanDate = DateTime.Now, ReturnDate = DateTime.Now.AddDays(12) },
                new Loan { LoanId = 4, CustomerId = 4, BookId = 4, LoanDate = DateTime.Now, ReturnDate = DateTime.Now.AddDays(15) },
                new Loan { LoanId = 5, CustomerId = 5, BookId = 5, LoanDate = DateTime.Now, ReturnDate = DateTime.Now.AddDays(11) },
                new Loan { LoanId = 6, CustomerId = 6, BookId = 6, LoanDate = DateTime.Now, ReturnDate = DateTime.Now.AddDays(13) }
            );

            modelBuilder.Entity<Reservation>().HasData(
                new Reservation { ReservationId = 1, CustomerId = 1, BookId = 2, ReservationDate = DateTime.Now, PickupDate = DateTime.Now.AddDays(2) },
                new Reservation { ReservationId = 2, CustomerId = 2, BookId = 3, ReservationDate = DateTime.Now, PickupDate = DateTime.Now.AddDays(1) },
                new Reservation { ReservationId = 3, CustomerId = 3, BookId = 4, ReservationDate = DateTime.Now, PickupDate = DateTime.Now.AddDays(3) },
                new Reservation { ReservationId = 4, CustomerId = 4, BookId = 5, ReservationDate = DateTime.Now, PickupDate = DateTime.Now.AddDays(4) },
                new Reservation { ReservationId = 5, CustomerId = 5, BookId = 6, ReservationDate = DateTime.Now, PickupDate = DateTime.Now.AddDays(5) },
                new Reservation { ReservationId = 6, CustomerId = 6, BookId = 1, ReservationDate = DateTime.Now, PickupDate = DateTime.Now.AddDays(6) }
            );
            modelBuilder.Entity<UserLogin>(entity =>
            {
                entity.HasKey(e => e.UserId);
                entity.Property(e => e.Username)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.PasswordHash)
                    .IsRequired()
                    .HasMaxLength(256);

                entity.Property(e => e.CreatedDate)
                    .IsRequired();

                entity.Property(e => e.LastLoginDate)
                    .IsRequired();

                // Seed data
                entity.HasData(
                    new UserLogin
                    {
                        UserId = 1,
                        Username = "admin",
                        PasswordHash = "admin",
                        CreatedDate = DateTime.Now,
                        LastLoginDate = DateTime.Now
                    },
                    new UserLogin
                    {
                        UserId = 2,
                        Username = "dat",
                        PasswordHash = "123",
                        CreatedDate = DateTime.Now,
                        LastLoginDate = DateTime.Now
                    }
                );
            });
        }

    }
}
