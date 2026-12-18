using System;
using System.IO;
using System.Threading.Tasks;
using System.Xml;
using MovieBead.Persist;
using Newtonsoft.Json;

namespace MovieBead.Persist
{
    public interface IFileHandler
    {
        string HandlerMessage { get; set; }
        Task SaveMoviesAsync(List<MovieData> movies);
        Task<List<MovieData>> LoadMoviesAsync();
    }
}