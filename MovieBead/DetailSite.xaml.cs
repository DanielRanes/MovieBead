using Microsoft.Maui.Controls;
using MovieBead.Model;
using MovieBead.Model.DTO;
using System;
using System.Linq;

namespace MovieBead
{
    public partial class DetailSite : ContentPage
    {
        private readonly MovieBeadModel movieModel;
        private readonly FullMovie currentMovie;

        public DetailSite(FullMovie movie, MovieBeadModel model)
        {
            InitializeComponent();
            currentMovie = movie;
            movieModel = model;

            TitleLabel.Text = movie.Title;
            ReleasedLabel.Text = $"Release date: {movie.Released}";
            RatingLabel.Text = $"Rating: {movie.imdbRating}";
            BudgetLabel.Text = $"Budget: {movie.BoxOffice}";
            DirectorLabel.Text = $"Director: {movie.Director}";
            RuntimeLabel.Text = $"Runtime: {movie.Runtime}";
            GenreLabel.Text = $"Genre: {movie.Genre}";
            PlotLabel.Text = movie.Plot;
            ActorsLabel.Text = $"Actors: {movie.Actors}";

            if (!string.IsNullOrEmpty(movie.Poster) && movie.Poster != "N/A")
            {
                PosterImage.Source = movie.Poster;
            }
        }

        #region OnDeleteClicked Button
        private async void OnDeleteClicked(object? sender, EventArgs e)
        {
            FullMovie? item = movieModel.FavoriteMovies.FirstOrDefault(m => m.imdbID == currentMovie.imdbID);
            if (item != null)
            {
                await movieModel.RemoveFavoriteAsync(currentMovie);
            }
            await Navigation.PopAsync();
        }
        #endregion

        #region Navbar
        private async void OnNavigateToMainClicked(object? sender, EventArgs e)
        {
            if (Application.Current is App app)
            {
                await app.NavigateTo("mainsite");
            }
        }
        private async void OnNavigateToFavsClicked(object? sender, EventArgs e)
        {
            if (Application.Current is App app)
            {
                await app.NavigateTo("favs");
            }
        }
        #endregion
    }
}