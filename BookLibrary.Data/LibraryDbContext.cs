using Microsoft.EntityFrameworkCore;
using BookLibrary.Core.Models;

namespace BookLibrary.Data
{
    public class LibraryDbContext : DbContext
    {
        // Таблицы в базе данных
        public DbSet<Book> Books { get; set; }
        public DbSet<Author> Authors { get; set; }

        // Конструктор с параметрами
        public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options)
        {
        }

        // Конструктор без параметров
        public LibraryDbContext() : base()
        {
        }

        // Настройка подключения к SQLite
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlite("Data Source=booklibrary.db");
            }
        }

        // Настройка моделей при создании БД
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Настройка связи Author-Book
            modelBuilder.Entity<Book>()
                .HasOne(b => b.Author)
                .WithMany()
                .HasForeignKey(b => b.AuthorId);
        }
    }
}