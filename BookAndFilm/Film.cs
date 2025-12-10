using System;
using System.Collections.Generic;
using System.Text;

namespace BookAndFilm
{
    internal class Film
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime ReleaseDate { get; set; }
        public int LengthInMinutes { get; set; }

        public Film(string title, string description, DateTime releaseDate, int lengthInMinutes)
        {
            Title = title;
            Description = description;
            ReleaseDate = releaseDate;
            LengthInMinutes = lengthInMinutes;
        }
    }
}
