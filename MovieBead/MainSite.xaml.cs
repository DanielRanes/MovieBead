using Microsoft.Maui.Controls;
using MovieBead.Model;
using MovieBead.Model.DTO;
using System;
using System.Threading.Tasks;

namespace MovieBead
{
    public partial class MainSite : ContentPage
    {
        private readonly MovieBeadModel movieModel;

        public MainSite(MovieBeadModel mod)
        {
            InitializeComponent();
            movieModel = mod;
            BindingContext = movieModel;
        }
        #region OnAppearing / OnDisappearing
        protected override async void OnAppearing()
        {
            base.OnAppearing();
            movieModel.SearchedMoviesChanged -= OnSearchedMoviesChanged;
            movieModel.SearchedMoviesChanged += OnSearchedMoviesChanged;
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            movieModel.SearchedMoviesChanged -= OnSearchedMoviesChanged;
        }
        #endregion
        private void OnSearchedMoviesChanged(object? sender, EventArgs e)
        {
            ViewSearchedMovies();
        }

        private void ViewSearchedMovies()
        {
            MoviesContainerLayout.Children.Clear();

            foreach (SearchedMovie movie in movieModel.SearchedMovies)
            {
                Border movieFrame = new Border
                {
                    Padding = 12,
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
                    Text = $"{movie.Title}\n{movie.Year}",
                    FontSize = 14,
                    VerticalOptions = LayoutOptions.Center
                };
                Grid.SetColumn(infoLabel, 1);

                Button favButton = new Button
                {
                    Text = "Favs",
                    VerticalOptions = LayoutOptions.Center,
                    CommandParameter = movie
                };
                favButton.Clicked += OnAddToFavsClicked;
                Grid.SetColumn(favButton, 2);

                itemGrid.Children.Add(posterImage);
                itemGrid.Children.Add(infoLabel);
                itemGrid.Children.Add(favButton);

                movieFrame.Content = itemGrid;
                MoviesContainerLayout.Children.Add(movieFrame);
            }
        }

        #region SearchButton
        private async void OnSearchButtonClicked(object? sender, EventArgs e)
        {
            MessageLabel.Text = string.Empty;
            bool success = await movieModel.CheckSearchMoviesByTitleAsync(SearchInputBar.Text);

            if (!success || !string.IsNullOrEmpty(movieModel.ErrorMessage))
            {
                MessageLabel.Text = movieModel.ErrorMessage ?? string.Empty;
            }
        }
        #endregion

        #region FavsButton
        private async void OnAddToFavsClicked(object? sender, EventArgs e)
        {
            if (sender is not Button clickedButton || clickedButton.CommandParameter is not SearchedMovie movie)
            {
                MessageLabel.Text = "Hiba történt a kedvencekhez adás során.";
                return;
            }

            await movieModel.TryAddFavoriteByIdAsync(movie.imdbID);
            MessageLabel.Text = movieModel.ErrorMessage ?? string.Empty;
        }
        #endregion

        #region Nav to Favs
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