using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace MovieBead.Persist
{
    public class MovieJsonPers : IFileHandler
    {
        public string HandlerMessage { get; set; } = string.Empty;

        public async Task SaveMoviesAsync(List<MovieData> movies)
        {
            try
            {
                string fileName = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "movies.json");
                string json = JsonConvert.SerializeObject(movies);
                await File.WriteAllTextAsync(fileName, json);
            }
            catch (Exception ex)
            {
                HandlerMessage = $"Hiba történt a filmek mentése során: {ex.Message}";
            }
        }

        public async Task<List<MovieData>> LoadMoviesAsync()
        {
            try
            {
                string fileName = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "movies.json");
                if (!File.Exists(fileName))
                {
                    return new List<MovieData>();
                }
                string json = await File.ReadAllTextAsync(fileName);
                return JsonConvert.DeserializeObject<List<MovieData>>(json) ?? new List<MovieData>();
            }
            catch (Exception ex)
            {
                HandlerMessage = $"Hiba történt a filmek betöltése során: {ex.Message}";
                return new List<MovieData>();
            }
        }
    }
}

