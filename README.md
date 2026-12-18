# MovieBead

A .NET MAUI application for searching movies via the OMDb API, viewing full movie details, and managing a local list of favorite movies saved as JSON.

## Features

- **Movie Search (`MainSite`):** Search movies by title using the OMDb API (`?s=`) and add results to your favorites list.
- **Favorites List (`FavsSite`):** View saved favorite movies and open their detailed information page.
- **Movie Details (`DetailSite`):** View release date, IMDb rating, box office, director, runtime, genre, plot, actors, and poster, or remove the movie from favorites.
- **JSON Persistence (`MovieJsonPers`):** Saves and loads favorite movies as `movies.json` inside the local application data folder (`Environment.SpecialFolder.LocalApplicationData`).

## Project Structure

- `App.xaml.cs` — Initializes `MovieJsonPers` and `MovieBeadModel`, loads favorites on startup, and manages navigation across pages.
- `Model/MovieBeadModel.cs` — Handles OMDb API requests, search/favorite state, events, and persistence calls.
- `Persist/IFileHandler.cs` & `Persist/MovieJsonPers.cs` — Defines and implements JSON file storage using `Newtonsoft.Json`.
- `MainSite.xaml` / `MainSite.xaml.cs` — Search screen and search results list.
- `FavsSite.xaml` / `FavsSite.xaml.cs` — Saved favorites list.
- `DetailSite.xaml` / `DetailSite.xaml.cs` — Detailed view for a selected movie and favorite removal.

## Setup & API Key Instructions

1. **Clone the repository:**
   ```bash
   git clone [https://github.com/DanielRanes/MovieBead.git](https://github.com/DanielRanes/MovieBead.git)
   cd MovieBead
   ```

2. **Get an OMDb API key:**
   Obtain an API key from the OMDb API website.

3. **Configure your API key locally:**
   Open `MovieBeadModel.cs` and replace the placeholder value in `apiKey` with your own key when running the app locally:
   ```csharp
   private readonly string apiKey = "put your own api key here";
   ```

4. **Keep your local API key out of commits (optional):**
   If you paste your real key locally for testing and want Git to ignore local changes to `MovieBeadModel.cs`, run:
   ```bash
   git update-index --skip-worktree MovieBeadModel.cs
   ```
   To re-enable tracking later:
   ```bash
   git update-index --no-skip-worktree MovieBeadModel.cs
   ```

5. **Build and run:**
   Open the solution in Visual Studio (with the .NET MAUI workload installed) and run it on your target platform.
````[cite: 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11]
