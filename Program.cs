using LibrarySystem.Data;
using LibrarySystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System;
using System.Globalization;

public class Program
{
    public static void Main(string[] args)
    {
        DesignTimeDbContextFactory dbContextFactory = new DesignTimeDbContextFactory();
        var context = dbContextFactory.CreateDbContext();

        CreateBaseData(context);

        ShowMenu(context);

        context.Database.Migrate();
        context.SaveChangesAsync();
    }

    private static void ShowMenu(LibrarySystemContext librarySystemContext)
    {
        Console.WriteLine("1 - Показать все книги\n2 - Добавить новую книгу\n3 - Показать все издательства\n0 - Выход\n");
        Console.Write("Выберите пункт меню: ");
        var target = Console.ReadLine();
        if (!string.IsNullOrEmpty(target))
        {
            switch (target)
            {
                case "1":
                    ShowAllBooks(librarySystemContext);
                    break;
                case "2":
                    AddNewBook(librarySystemContext);
                    break;
                case "3":
                    ShowAllPublishers(librarySystemContext);
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Выберите пункт из списка меню...");
                    ShowMenu(librarySystemContext);
                    break;
            }
        }
    }

    private static void ShowAllPublishers(LibrarySystemContext librarySystemContext)
    {
        var arr = librarySystemContext.Publishers.ToArray();

        for (int i = 0; i < arr.Length; i++)
        {
            Console.WriteLine($"{i + 1}) {arr[i].Name}");
        }

        Console.WriteLine();
        ShowMenu(librarySystemContext);
    }

    private static void AddNewBook(LibrarySystemContext librarySystemContext)
    {
        var arrayPublishers = librarySystemContext.Publishers.ToArray();

        Console.WriteLine($"Выберите издательство из списка и введите его Id:");

        for (int i = 0; i < librarySystemContext.Publishers.Count(); i++)
        {
            Console.WriteLine($"{i + 1}) Наименовние: {arrayPublishers[i].Name}, Id: {arrayPublishers[i].Id}");    
        }
        
        Console.Write($"Введите id: ");
        var id = Console.ReadLine();

        if (!string.IsNullOrEmpty(id))
        {
            if (librarySystemContext.Publishers.FirstOrDefault(x => x.Id.ToString().ToLower() == id.ToLower()) is Publisher publisher)
            {
                var nameAuthor = string.Empty;
                var title = string.Empty;
                var price = string.Empty;
                var isbn = string.Empty;

                Console.Write($"Введите имя Автора: ");
                nameAuthor = Console.ReadLine();
                Console.WriteLine();

                Console.Write("Введите название произведения: ");
                title = Console.ReadLine();
                Console.WriteLine();

                Console.Write("Введите стоимость книги: ");
                price = Console.ReadLine();
                Console.WriteLine();

                while(!decimal.TryParse(price, NumberStyles.Number, CultureInfo.CurrentCulture, out var checkPrice))
                {
                    Console.WriteLine("Вы ввели не число!");
                    Console.Write("Введите стоимость книги: ");
                    price = Console.ReadLine();
                    Console.WriteLine();
                }

                
                Console.Write("Введите isbn: ");
                isbn = Console.ReadLine();
                Console.WriteLine();

                while(librarySystemContext.Books.FirstOrDefault(x => x.Isbn == isbn) != null)
                {
                    Console.WriteLine("Isbn должен быть уникальным!");
                    Console.Write("Введите isbn: ");
                    isbn = Console.ReadLine();
                    Console.WriteLine();
                }

                var book = new Book
                {
                    AuthorName = nameAuthor,
                    Id = Guid.NewGuid(),
                    Price = decimal.Parse(price),
                    Title = title,
                    Publisher = publisher,
                    Isbn = isbn
                };

                librarySystemContext.Books.Add(book);
                librarySystemContext.SaveChanges();

                Console.WriteLine("Книга успешно добавлена!\n");
                
                ShowMenu(librarySystemContext);
            }
            else
            {
                Console.WriteLine("Издателсьвто не найдено");
                ShowMenu(librarySystemContext);
            }
        }

    }

    private static void ShowAllBooks(LibrarySystemContext librarySystemContext)
    {
        foreach (var book in librarySystemContext.Books)
        {
            Console.WriteLine($"Книга [{book.Title}] (автор: [{book.AuthorName}]) - [{book.Price}] руб., издательство:[{book.Publisher.Name}]");
        }
        Console.WriteLine();

        ShowMenu(librarySystemContext);
    }

    private static void CreateBaseData(LibrarySystemContext context)
    {
        var firstPublisher = new Publisher
        {
            Name = "Эксмо",
            Address = "г.Москва",
            EstablishedYear = new DateTime(1992, 12, 31),
            Id = Guid.NewGuid()
        };

        var secondPublisher = new Publisher
        {
            Name = "Азбука",
            Address = "г.Санкт-Петербург",
            EstablishedYear = new DateTime(1998, 08, 10),
            Id = Guid.NewGuid()
        };

        if (!context.Publishers.Contains(firstPublisher) && context.Publishers.Contains(secondPublisher))
        {
            context.Publishers.Add(firstPublisher);
            context.Publishers.Add(secondPublisher);
        }

        var existingPublisher = context.Publishers.FirstOrDefault(x => x.Name == "Эксмо");

        if (existingPublisher != null)
        {
            var book1 = new Book()
            {
                AuthorName = "Стивенсон П.В.",
                Id = Guid.NewGuid(),
                Title = "Головняк",
                Isbn = "ISBN 323-3-12123-332-2",
                Price = (decimal)180.4,
                Publisher = existingPublisher,
            };

            var book2 = new Book()
            {
                AuthorName = "Герберт Ш.А.",
                Id = Guid.NewGuid(),
                Title = "Ну тупые",
                Isbn = "ISBN 122-4-54523-67-1",
                Price = (decimal)202.8,
                Publisher = existingPublisher,
            };

            if (!context.Books.Contains(book1) && context.Books.Contains(book2))
            {
                context.Books.Add(book1);
                context.Books.Add(book2);

                context.SaveChanges();
            }
        }


        existingPublisher = context.Publishers.FirstOrDefault(x => x.Name == "Азбука");

        if (existingPublisher != null)
        {
            var book1 = new Book()
            {
                AuthorName = "Франк А.В.",
                Id = Guid.NewGuid(),
                Title = "Тупей быстро с нами",
                Isbn = "ISBN 141-3-5445-32-2",
                Price = (decimal)300.99,
                Publisher = existingPublisher,
            };

            var book2 = new Book()
            {
                AuthorName = "Андреев С.Д.",
                Id = Guid.NewGuid(),
                Title = "Принципиальные",
                Isbn = "ISBN 632-3-67664-55-1",
                Price = (decimal)145.5,
                Publisher = existingPublisher,
            };

            if (!context.Books.Contains(book1) && context.Books.Contains(book2))
            {
                context.Books.Add(book1);
                context.Books.Add(book2);

                context.SaveChanges();
            }
        }
    }
}