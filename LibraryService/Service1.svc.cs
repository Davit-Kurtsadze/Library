using System;
using System.Collections.Generic;
using System.Linq;

namespace LibraryService
{
    public class Service1 : IBookService 
    {
        LibraryDBEntities db = new LibraryDBEntities();

        public List<Book> GetAllBooks()
        {
            try
            {
                return db.Books.ToList();
            }
            catch (Exception)
            {
                return new List<Book>();
            }
        }

        public string AddBook(Book book)
        {
            if (book == null) return "მონაცემები არ არის გამოგზავნილი";
            if (string.IsNullOrWhiteSpace(book.Title)) return "სათაური აუცილებელია";
            if (book.Price <= 0) return "ფასი უნდა იყოს დადებითი რიცხვი";

            try
            {
                db.Books.Add(book);
                db.SaveChanges();
                return "წიგნი წარმატებით დაემატა";
            }
            catch (Exception ex)
            {
                return "ბაზაში ჩაწერის შეცდომა: " + ex.Message;
            }
        }

        public string UpdateBook(Book book)
        {
            try
            {
                var existingBook = db.Books.Find(book.Id);

                if (existingBook == null)
                {
                    return "წიგნი ვერ მოიძებნა!";
                }

                existingBook.Title = book.Title;
                existingBook.Author = book.Author;
                existingBook.Year = book.Year;
                existingBook.Price = book.Price;

                db.SaveChanges();

                return "წიგნის მონაცემები წარმატებით განახლდა!";
            }
            catch (Exception ex)
            {
                return "შეცდომა განახლებისას: " + ex.Message;
            }
        }

        public string DeleteBook(string id)
        {
            try
            {
                int bookId = int.Parse(id);
                var book = db.Books.Find(bookId);

                if (book != null)
                {
                    db.Books.Remove(book);
                    db.SaveChanges();
                    return "წიგნი წაიშალა";
                }
                return "წიგნი ვერ მოიძებნა";
            }
            catch (Exception)
            {
                return "არასწორი ID ფორმატი ან ბაზის შეცდომა";
            }
        }
    }
}