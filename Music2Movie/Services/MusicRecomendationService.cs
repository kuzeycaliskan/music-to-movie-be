using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Music2Movie.Models;

namespace Music2Movie.Services;

public class MovieRecommendationService : IMovieRecommendationService
{
    private readonly HttpClient _httpClient;
    private readonly string _omdbApiKey;
    private readonly string _recommenderApiUrl;
    private readonly string _defaultPosterUrl;

    public MovieRecommendationService(IHttpClientFactory factory, IConfiguration config)
    {
        _httpClient = factory.CreateClient();
        _omdbApiKey = config["ExternalServices:OMDbApiKey"];
        _recommenderApiUrl = config["ExternalServices:RecommendationApiUrl"];
        _defaultPosterUrl = config["ExternalServices:DefaultPosterUrl"];
    }

    public async Task<List<MovieRecommendation>> GetRecommendationsAsync(string genre)
    {
        if (string.IsNullOrEmpty(genre) || genre.Equals("unknown", StringComparison.OrdinalIgnoreCase))
        {
            return new List<MovieRecommendation>();
        }

        var initialRecommendations = await GetRecommendationsFromMLModel(genre);
        if (initialRecommendations == null || !initialRecommendations.Any())
        {
            return new List<MovieRecommendation>();
        }

        var enrichedTasks = initialRecommendations.Select(EnrichWithPosterAsync);
        var enrichedRecommendations = await Task.WhenAll(enrichedTasks);

        return enrichedRecommendations.ToList();
    }

    private async Task<List<MovieRecommendation>> GetRecommendationsFromMLModel(string genre)
    {
        var requestUrl = $"{_recommenderApiUrl}/recommend?genre={Uri.EscapeDataString(genre)}";
        try
        {
            var response = await _httpClient.GetAsync(requestUrl);
            if (!response.IsSuccessStatusCode)
            {
                // Python servisinden bir hata geldiyse, bunu logla ve boş dön.
                var errorContent = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"--- PYTHON API HATASI ({response.StatusCode}) ---: {errorContent}");
                return new List<MovieRecommendation>();
            }

            var json = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var tempRecommendations = JsonSerializer.Deserialize<List<PythonMovieRecommendation>>(json, options);;
            // System.Console.WriteLine($"--- RECOMMENDATION Response---");
            // System.Console.WriteLine($"Generating recommendations url for genre {JsonSerializer.Serialize(tempRecommendations)}");

            return tempRecommendations?.Select(t => new MovieRecommendation
            {
                Title = t.Title,
                Imdb = t.VoteAverage,
                EmotionScore = t.EmotionScore,
                FinalScore = t.FinalScore,
                GenreGroup = t.GenreGroup
            }).ToList() ?? new List<MovieRecommendation>();
        }
        catch (Exception ex)
        {
            // Python servisine hiç ulaşılamazsa (örn: kapalıysa), hatayı logla ve boş dön.
            Console.WriteLine($"--- PYTHON API BAĞLANTI HATASI ---: {ex.Message}");
            return new List<MovieRecommendation>();
        }
    }
    private async Task<MovieRecommendation> EnrichWithPosterAsync(MovieRecommendation movie)
    {
        var requestUrl = $"http://www.omdbapi.com/?t={Uri.EscapeDataString(movie.Title)}&apikey={_omdbApiKey}";
        var response = await _httpClient.GetAsync(requestUrl);

        string posterUrl = _defaultPosterUrl; 

        if (response.IsSuccessStatusCode)
        {
            var json = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);
            
            if (doc.RootElement.TryGetProperty("Poster", out var posterElement))
            {
                var url = posterElement.GetString();
                if (!string.IsNullOrEmpty(url) && url != "N/A")
                {
                    posterUrl = url;
                }
            }
        }
        
        movie.PosterUrl = posterUrl;
        return movie;
    }
}