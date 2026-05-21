using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BCrypt.Net;
using System.Data.SqlClient;

namespace BookNest
{
    public class Book
    {
        public int BookID { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string Genre { get; set; }
        public string PDFPath { get; set; }
        public string CoverImagePath { get; set; }


        public Book(int bookID, string title, string author, string genre, string pdfPath, string coverImagePath = "")
        {
            BookID = bookID;
            Title = title;
            Author = author;
            Genre = genre;
            PDFPath = pdfPath;
            CoverImagePath = coverImagePath;
        }
        

      

    }

}
