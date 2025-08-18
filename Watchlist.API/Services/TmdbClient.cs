using System.Net.Http.Json;
using Watchlist.API.Contracts;
using static Watchlist.API.Contracts.ContractDto;

namespace Watchlist.API.Services
{
    //Servisdir
    public interface ITmdbClient
    {
        Task<IReadOnlyList<SearchResult>> SearchAsync(string query, CancellationToken ct = default);
        Task<MovieDetails?> GetMovieDetailsAsync(int movieId, CancellationToken ct = default);
        string? BuildPosterUrl(string? posterPath, int width = 500);
    }

    public sealed class TmdbClient : ITmdbClient
    {
        private readonly HttpClient _http;
        private readonly string _apiKey;
        //HttpClient TMDb API'a sorgu atmaq ucun istifade olunur IConfig jsondan api_key ve baseurl oxumaq ucun lazimdir
        public TmdbClient(HttpClient http, IConfiguration cfg)
        {
            _http = http;
            _apiKey = cfg["Tmdb:ApiKey"] ?? throw new InvalidOperationException("Tmdb:ApiKey missing");
        }
        //Axtarilan kino API'a get sorgusu gonderir
        public async Task<IReadOnlyList<SearchResult>> SearchAsync(string query, CancellationToken ct = default)
        {
            var url = $"search/movie?query={Uri.EscapeDataString(query)}&api_key={_apiKey}";
            //daha sonra json formati list halina cevrilir
            var dto = await _http.GetFromJsonAsync<SearchResponse>(url, ct);
            return dto.results.Select(x => new SearchResult(x.id, x.title, x.overview, x.poster_path)).ToList();
                  
        }
        //Filmin melumatlarini cekir
        public async Task<MovieDetails?> GetMovieDetailsAsync(int movieId, CancellationToken ct = default)
        {
            var url = $"https://api.themoviedb.org/3/movie/{movieId}?api_key={_apiKey}"; 
            var result = await _http.GetFromJsonAsync<MovieDetails>(url, ct);
            return result;
        }

        public string? BuildPosterUrl(string? posterPath, int width = 500)
        {
            if (string.IsNullOrWhiteSpace(posterPath)) return null;
            return $"https://image.tmdb.org/t/p/w{width}{posterPath}";
        }

        // DTOlarin uygunlgu TMDb
        private sealed record SearchResponse(List<SearchItem>? results);
        private sealed record SearchItem(int id, string title, string overview, string? poster_path);
    }

    public sealed record MovieDetails(int id, string title, string overview, double vote_average, string? poster_path);
}
