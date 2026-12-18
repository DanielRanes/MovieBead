using System;
using System.Collections.Generic;
using System.Text;

namespace MovieBead.Model.DTO
{
    public class SearchResponse
    {
        public SearchedMovie[]? Search { get; set; }

        public string? Response { get; set; }
    }
}
