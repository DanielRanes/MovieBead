using System;
using System.Collections.Generic;
using System.Text;

namespace MovieBead.Persist
{
    public class MovieData
    {
        public string imdbID { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Year { get; set; } = string.Empty;
        public string Rated { get; set; } = string.Empty;
        public string Released { get; set; } = string.Empty;
        public string Runtime { get; set; } = string.Empty;
        public string Genre { get; set; } = string.Empty;
        public string Director { get; set; } = string.Empty;
        public string Actors { get; set; } = string.Empty;
        public string Plot { get; set; } = string.Empty;
        public string Poster { get; set; } = string.Empty;
        public string imdbRating { get; set; } = string.Empty;
        public string BoxOffice { get; set; } = string.Empty;
    }
}
