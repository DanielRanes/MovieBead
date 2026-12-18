using MovieBead.Model.DTO;
using MovieBead.Persist;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace MovieBead.Model
{
    public class MovieBeadModel
    {
        private readonly string apiKey = "Your IMDb API Key";
        private readonly IFileHandler? _IfileHandler;

        public List<SearchedMovie> SearchedMovies { get; set; } = new List<SearchedMovie>();
        public List<FullMovie> FavoriteMovies { get; set; } = new List<FullMovie>();
        public string? ErrorMessage { get; set; } = null;

        public MovieBeadModel(IFileHandler? fileHandler)
        {
            _IfileHandler = fileHandler;
        }

        #region Events
        public event EventHandler? FavoritesChanged;
        public event EventHandler? SearchedMoviesChanged;
        #endregion

        #region Api Tasks
        private async Task<SearchResponse?> SearchMovieByTitleAsync(string movieTitle)
        {
            try
            {
                Uri uri = new Uri("http://www.omdbapi.com/?s=" + movieTitle + "&apikey=" + apiKey);

                using HttpClient client = new HttpClient();
                using HttpResponseMessage response = await client.GetAsync(uri);

                if (!response.IsSuccessStatusCode)
                {
                    ErrorMessage = $"Hiba történt a keresés során: {response.ReasonPhrase}";
                    return null;
                }

                string jsonContent = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<SearchResponse>(jsonContent);
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Hálózati vagy feldolgozási hiba: {ex.Message}";
                return null;
            }
        }

        private async Task<FullMovie?> SearchMovieByIDAsync(string imdbId)
        {
            try
            {
                Uri uri = new Uri("http://www.omdbapi.com/?i=" + imdbId + "&apikey=" + apiKey);

                using HttpClient client = new HttpClient();
                using HttpResponseMessage response = await client.GetAsync(uri);

                if (!response.IsSuccessStatusCode)
                {
                    ErrorMessage = $"Hiba történt a lekérdezés során: {response.ReasonPhrase}";
                    return null;
                }

                string jsonContent = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<FullMovie>(jsonContent);
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Hálózati vagy feldolgozási hiba: {ex.Message}";
                return null;
            }
        }
        #endregion

        #region SearchMoviesCheckAsync
        public async Task<FullMovie?> CheckMovieByIdAsync(string movieId)
        {
            ErrorMessage = null;

            if (string.IsNullOrWhiteSpace(movieId))
            {
                ErrorMessage = "Az IMDb ID üres.";
                return null;
            }

            FullMovie? movie = await SearchMovieByIDAsync(movieId);

            if (movie == null || string.IsNullOrWhiteSpace(movie.Title))
            {
                if (string.IsNullOrEmpty(ErrorMessage))
                {
                    ErrorMessage = "Nem sikerült betölteni a film adatait.";
                }
                return null;
            }

            return movie;
        }

        public async Task<bool> CheckSearchMoviesByTitleAsync(string query)
        {
            ErrorMessage = null;
            SearchedMovies.Clear();

            if (string.IsNullOrWhiteSpace(query))
            {
                ErrorMessage = "Kérlek írj be egy filmnevet a kereséshez!";
                SearchedMoviesChanged?.Invoke(this, EventArgs.Empty);
                return false;
            }

            SearchResponse? apiResponse = await SearchMovieByTitleAsync(query);

            if (apiResponse == null || apiResponse.Response != "True" || apiResponse.Search == null)
            {
                if (string.IsNullOrEmpty(ErrorMessage))
                {
                    ErrorMessage = "Nincs találat a megadott keresésre.";
                }
                SearchedMoviesChanged?.Invoke(this, EventArgs.Empty);
                return false;
            }

            SearchedMovies = apiResponse.Search.Select(movieItem => new SearchedMovie()
            {
                Title = movieItem.Title ?? string.Empty,
                Year = movieItem.Year ?? string.Empty,
                Poster = movieItem.Poster ?? string.Empty,
                imdbID = movieItem.imdbID ?? string.Empty
            }).ToList();

            SearchedMoviesChanged?.Invoke(this, EventArgs.Empty);
            return true;
        }
        #endregion

        #region File Methods
        public async Task LoadFavoritesOnStartupAsync()
        {
            if (_IfileHandler == null)
                return;

            List<MovieData> savedMovies = await _IfileHandler.LoadMoviesAsync();
            FavoriteMovies = savedMovies.Select(m => new FullMovie
            {
                imdbID = m.imdbID,
                Title = m.Title,
                Year = m.Year,
                Poster = m.Poster,
                imdbRating = m.imdbRating,
                Released = m.Released,
                Runtime = m.Runtime,
                Genre = m.Genre,
                Director = m.Director,
                Actors = m.Actors,
                Plot = m.Plot,
                BoxOffice = m.BoxOffice
            }).ToList();

            if (!string.IsNullOrEmpty(_IfileHandler.HandlerMessage))
            {
                ErrorMessage = _IfileHandler.HandlerMessage;
            }

            FavoritesChanged?.Invoke(this, EventArgs.Empty);
        }

        public async Task SaveFavoritesAsync()
        {
            if (_IfileHandler == null)
                return;

            List<MovieData> moviesToSave = FavoriteMovies.Select(m => new MovieData
            {
                imdbID = m.imdbID,
                Title = m.Title,
                Year = m.Year,
                Poster = m.Poster,
                imdbRating = m.imdbRating,
                Released = m.Released,
                Runtime = m.Runtime,
                Genre = m.Genre,
                Director = m.Director,
                Actors = m.Actors,
                Plot = m.Plot,
                BoxOffice = m.BoxOffice
            }).ToList();

            await _IfileHandler.SaveMoviesAsync(moviesToSave);

            if (!string.IsNullOrEmpty(_IfileHandler.HandlerMessage))
            {
                ErrorMessage = _IfileHandler.HandlerMessage;
            }
        }
        #endregion

        #region Favorite Management
        public async Task<bool> TryAddFavoriteByIdAsync(string? movieId)
        {
            ErrorMessage = null;

            FullMovie? fullMovie = await CheckMovieByIdAsync(movieId ?? string.Empty);
            if (fullMovie == null)
            {
                if (string.IsNullOrEmpty(ErrorMessage))
                {
                    ErrorMessage = "Nem sikerült betölteni a film adatait.";
                }
                return false;
            }

            if (FavoriteMovies.Any(m => m.imdbID == fullMovie.imdbID))
            {
                ErrorMessage = "Ez a film már rajta van a kedvencek listáján.";
                return false;
            }

            FavoriteMovies.Add(fullMovie);
            await SaveFavoritesAsync();
            FavoritesChanged?.Invoke(this, EventArgs.Empty);

            ErrorMessage = $"{fullMovie.Title} hozzáadva a kedvencekhez!";
            return true;
        }

        public async Task AddFavoriteAsync(FullMovie movie)
        {
            if (!FavoriteMovies.Any(m => m.imdbID == movie.imdbID))
            {
                FavoriteMovies.Add(movie);
                await SaveFavoritesAsync();
                FavoritesChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        public async Task RemoveFavoriteAsync(FullMovie movie)
        {
            FullMovie? itemToRemove = FavoriteMovies.FirstOrDefault(m => m.imdbID == movie.imdbID);
            if (itemToRemove != null)
            {
                FavoriteMovies.Remove(itemToRemove);
                await SaveFavoritesAsync();
                FavoritesChanged?.Invoke(this, EventArgs.Empty);
            }
        }
        #endregion
    }
}