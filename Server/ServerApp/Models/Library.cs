using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
namespace ServerApp.Models;
public class Librarian { public int Id {get;set;} [Required] public string Name {get;set;} = ""; [Required, EmailAddress] public string Email {get;set;} = ""; [Required] public string PasswordHash {get;set;} = ""; }
public class Book { public int Id {get;set;} [Required] public string Title {get;set;} = ""; [Required] public string Author {get;set;} = ""; public string Status {get;set;} = "Available"; public int? LibrarianId {get;set;} public Librarian? Librarian {get;set;} }
public class BorrowRequest { public int Id {get;set;} public int LibrarianId {get;set;} public Librarian? Librarian {get;set;} public int BookId {get;set;} public Book? Book {get;set;} public DateTime RequestDate {get;set;} = DateTime.UtcNow; public string Status {get;set;} = "Pending"; }
public class LibraryDb(DbContextOptions<LibraryDb> options) : DbContext(options) { public DbSet<Librarian> Librarians => Set<Librarian>(); public DbSet<Book> Books => Set<Book>(); public DbSet<BorrowRequest> BorrowRequests => Set<BorrowRequest>(); protected override void OnModelCreating(ModelBuilder b) { b.Entity<Librarian>().HasIndex(x=>x.Email).IsUnique(); } }
