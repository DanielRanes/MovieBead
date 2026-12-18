using Microsoft.Maui.Controls;
using MovieBead.Model;
using MovieBead.Model.DTO;
using System;

namespace MovieBead
{
    public partial class FavsSite : ContentPage
    {
        private readonly MovieBeadModel movieModel;

        public FavsSite(MovieBeadModel model)
        {
            InitializeComponent();
            movieModel = model;
        }

        #region OnAppearing / OnDisappearing
        protected override void OnAppearing()
        {
            base.OnAppearing();
            movieModel.FavoritesChanged -= OnFavoritesChanged;
            movieModel.FavoritesChanged += OnFavoritesChanged;
            LoadFavorites();
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            movieModel.FavoritesChanged -= OnFavoritesChanged;
        }

        private void OnFavoritesChanged(object? sender, EventArgs e)
        {
            LoadFavorites();
        }
        #endregion

        #region LoadFavorites (On view)
        private void LoadFavorites()
        {
            FavsContainerLayout.Children.Clear();

            foreach (FullMovie movie in movieModel.FavoriteMovies)
            {
                Border movieFrame = new Border
                {
                    Padding = 12
                };

                Grid itemGrid = new Grid
                {
                    ColumnDefinitions =
                    {
                        new ColumnDefinition { Width = GridLength.Auto },
                        new ColumnDefinition { Width = GridLength.Star },
                        new ColumnDefinition { Width = GridLength.Auto }
                    },
                    ColumnSpacing = 10,
                    VerticalOptions = LayoutOptions.Center
                };

                Image posterImage = new Image
                {
                    WidthRequest = 50,
                    HeightRequest = 75,
                    Aspect = Aspect.AspectFill
                };

                if (!string.IsNullOrEmpty(movie.Poster) && movie.Poster != "N/A")
                {
                    posterImage.Source = movie.Poster;
                }
                Grid.SetColumn(posterImage, 0);

                Label infoLabel = new Label
                {
                    Text = $"{movie.Title}\n{movie.Year} | {movie.imdbRating}",
                    FontSize = 14,
                    VerticalOptions = LayoutOptions.Center
                };
                Grid.SetColumn(infoLabel, 1);

                Button detailsButton = new Button
                {
                    Text = "Details",
                    VerticalOptions = LayoutOptions.Center,
                    CommandParameter = movie
                };
                detailsButton.Clicked += OnDetailsClicked;
                Grid.SetColumn(detailsButton, 2);

                itemGrid.Children.Add(posterImage);
                itemGrid.Children.Add(infoLabel);
                itemGrid.Children.Add(detailsButton);

                movieFrame.Content = itemGrid;
                FavsContainerLayout.Children.Add(movieFrame);
            }
        }
        #endregion

        #region OnDetailsClicked Button
        private async void OnDetailsClicked(object? sender, EventArgs e)
        {
            if (sender is Button button && button.CommandParameter is FullMovie movie)
            {
                await Navigation.PushAsync(new DetailSite(movie, movieModel));
            }
        }
        #endregion

        #region OnNavigateToMainClicked Button
        private async void OnNavigateToMainClicked(object? sender, EventArgs e)
        {
            if (Application.Current is App app)
            {
                await app.NavigateTo("mainsite");
            }
        }
        #endregion
    }
}