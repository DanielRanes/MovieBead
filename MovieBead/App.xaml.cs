using Microsoft.Extensions.DependencyInjection;
using MovieBead.Model;
using MovieBead.Persist;

namespace MovieBead
{
    public partial class App : Application
    {
        private MovieBeadModel _movieModel;
        private readonly IFileHandler _persist;
        private NavigationPage? _navigationPage;

        public App()
        {
            InitializeComponent();
            _persist = new MovieJsonPers(); // itt dől el hogy az interface a Json persist-et fogja használni
            _movieModel = new MovieBeadModel(_persist);
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            _navigationPage = new NavigationPage(new MainSite(_movieModel));
            _ = LoadFavoritesAsync();

            Window window = new Window(_navigationPage);
            window.Title = "MovieBead";

            return window;
        }

        private async Task LoadFavoritesAsync()
        {
            await _movieModel.LoadFavoritesOnStartupAsync();
        }
        public async Task NavigateTo(string pageName)
        {
            if (_navigationPage == null)
                return;

            switch (pageName)
            {
                case "mainsite":
                    await _navigationPage.PushAsync(new MainSite(_movieModel));
                    break;
                case "favs":
                    await _navigationPage.PushAsync(new FavsSite(_movieModel));
                    break;
            }
        }
    }
}