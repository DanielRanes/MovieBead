using System;
using System.Collections.Generic;
using System.Text;

namespace MovieBead.Model.DTO
{
    public class SearchedMovie
    {
        public string Title { get; set; } = string.Empty;
        public string Year { get; set; } = string.Empty;
        public string Poster { get; set; } = string.Empty;
        public string imdbID { get; set; } = string.Empty;
    }
}
