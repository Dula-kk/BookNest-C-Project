using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BCrypt.Net;
using System.Data.SqlClient;

namespace BookNest
{
    public static class CSVBackupManager
    {
        public static void ExportBooksToCSV(string filePath)
        {
            var books = DatabaseHelper.GetAllBooks();
            using (StreamWriter sw = new StreamWriter(filePath))
            {
                sw.WriteLine("BookID,Title,Author,Genre,PDFPath");
                foreach (var book in books)
                {
                    sw.WriteLine($"{book.BookID},{book.Title},{book.Author},{book.Genre},{book.PDFPath}");
                }
            }
        }

        public static void ImportBooksFromCSV(string filePath)
        {
            var lines = File.ReadAllLines(filePath).Skip(1); 
            foreach (var line in lines)
            {
                var parts = line.Split(',');
                if (parts.Length >= 5)
                {
                    Book book = new Book(0, parts[1], parts[2], parts[3], parts[4]);
                    DatabaseHelper.AddBook(book);
                }
            }
        }
    }

}
