using System;
using BookLibrary.Core.Models;
using BookLibrary.Core.Repositories;
using BookLibrary.Data;
using BookLibrary.Data.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace BookLibrary.ConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Тестирование репозитория книг...");

            // Создаем options для контекста SQLite
            var optionsBuilder = new DbContextOptionsBuilder<LibraryDbContext>();
            optionsBuilder.UseSqlite("Data Source=booklibrary.db");

            using var context = new LibraryDbContext(optionsBuilder.Options);

            // Создаем базу данных если ее нет
            Console.WriteLine("Создаем базу данных...");
            context.Database.EnsureCreated();

            // Создаем репозиторий
            IBookRepository bookRepository = new BookRepository(context);

            // Тестируем методы
            TestRepository(bookRepository, context);

            Console.WriteLine("Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }

        static void TestRepository(IBookRepository bookRepository, LibraryDbContext context)
        {
            // Очищаем базу для тестов (опционально)
            context.Database.EnsureDeleted();
            context.Database.EnsureCreated();

            // Добавляем тестовых авторов
            Console.WriteLine("1. Добавляем тестовых авторов...");
            var author1 = new Author { FullName = "Лев Толстой" };
            var author2 = new Author { FullName = "Федор Достоевский" };

            context.Authors.Add(author1);
            context.Authors.Add(author2);
            context.SaveChanges();
            Console.WriteLine($"   Добавлены авторы: {author1.FullName}, {author2.FullName}");

            Console.WriteLine("\n2. Добавляем тестовые книги...");

            var books = new List<Book>
            {
                new Book { Title = "Война и мир", Year = 1869, AuthorId = author1.Id },
                new Book { Title = "Анна Каренина", Year = 1877, AuthorId = author1.Id },
                new Book { Title = "Преступление и наказание", Year = 1866, AuthorId = author2.Id },
                new Book { Title = "Идиот", Year = 1869, AuthorId = author2.Id }
            };

            foreach (var book in books)
            {
                bookRepository.Add(book);
                Console.WriteLine($"   Добавлена: {book.Title}");
            }

            Console.WriteLine("\n3. Получаем все книги:");
            var allBooks = bookRepository.GetAll();
            foreach (var book in allBooks)
            {
                Console.WriteLine($"   - {book.Title} ({book.Year}) - {book.Author?.FullName}");
            }

            Console.WriteLine("\n4. Ищем книгу по названию 'Анна'...");
            var foundBooks = bookRepository.GetBooksByTitle("Анна");
            foreach (var book in foundBooks)
            {
                Console.WriteLine($"   Найдена: {book.Title} - {book.Author?.FullName}");
            }

            Console.WriteLine("\n5. Получаем книгу по ID...");
            var bookById = bookRepository.GetById(1);
            if (bookById != null)
            {
                Console.WriteLine($"   Книга с ID=1: {bookById.Title}");
            }

            Console.WriteLine("\n6. Обновляем книгу...");
            var bookToUpdate = bookRepository.GetById(1);
            if (bookToUpdate != null)
            {
                bookToUpdate.Title = "Война и мир (обновленное название)";
                bookRepository.Update(bookToUpdate);
                Console.WriteLine("   Книга обновлена!");
            }

            Console.WriteLine("\n7. Проверяем обновление...");
            var updatedBook = bookRepository.GetById(1);
            Console.WriteLine($"   Обновленное название: {updatedBook?.Title}");

            Console.WriteLine("\n8. Удаляем книгу...");
            bookRepository.Delete(2);
            Console.WriteLine("   Книга с ID=2 удалена!");

            Console.WriteLine("\n9. Проверяем результат после удаления:");
            var remainingBooks = bookRepository.GetAll();
            foreach (var book in remainingBooks)
            {
                Console.WriteLine($"   - {book.Title} (ID: {book.Id})");
            }
        }
    }
}