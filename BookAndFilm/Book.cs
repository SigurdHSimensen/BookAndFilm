using System;
using System.Collections.Generic;
using System.Text;

namespace BookAndFilm
{
    internal class Book
    {
        public string Title { get; set; }
        public int NumberOfPages { get; set; }
        public string Description { get; set; }
        public string PublicationDate { get; set; }
        
        public Book(string title, int numberOfPages, string description, string publicationDate)
        {
            Title = title;
            NumberOfPages = numberOfPages;
            Description = description;
            PublicationDate = publicationDate;
        }
    }
}
