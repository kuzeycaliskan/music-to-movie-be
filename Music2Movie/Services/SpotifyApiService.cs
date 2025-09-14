using System.Net.Http.Headers;
using System.Text.Json;
using Music2Movie.Models;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Music2Movie.Services;

public class SpotifyApiService : ISpotifyApiService
{
    private readonly HttpClient _httpClient;

    public SpotifyApiService(IHttpClientFactory factory)
    {
        _httpClient = factory.CreateClient();
    }

    public async Task<SpotifyUserProfile?> GetUserProfileAsync(string accessToken)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "https://api.spotify.com/v1/me");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        var response = await _httpClient.SendAsync(request);
        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync();
            System.Console.WriteLine($"--- SPOTIFY /me HATASI ---: {errorContent}");
        }

        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<SpotifyUserProfile>(json);
    }

    public async Task<SpotifyPagingObject<Playlist>?> GetUserPlaylistsAsync(string accessToken)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "https://api.spotify.com/v1/me/playlists?limit=50");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        var response = await _httpClient.SendAsync(request);
        if (!response.IsSuccessStatusCode) return null;

        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<SpotifyPagingObject<Playlist>>(json);
    }

// Services/SpotifyApiService.cs

    public async Task<SpotifyPagingObject<PlaylistTrack>?> GetPlaylistTracksAsync(string playlistId, string accessToken)
    {
        var allTracks = new List<PlaylistTrack>();
        var nextUrl = $"https://api.spotify.com/v1/playlists/{playlistId}/tracks?limit=100";
        int pageCounter = 1;

        Console.WriteLine($"--- BAŞLANGIÇ: '{playlistId}' ID'li playlist için şarkılar çekiliyor ---");

        while (!string.IsNullOrEmpty(nextUrl))
        {
            // --- YENİ LOGLAMA ---
            Console.WriteLine($"===> Sayfa {pageCounter}: İstek atılıyor -> {nextUrl}");

            var request = new HttpRequestMessage(HttpMethod.Get, nextUrl);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            var response = await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine($"!!! HATA: Sayfa {pageCounter} çekilemedi. Döngü durduruluyor.");
                break; 
            }

            var json = await response.Content.ReadAsStringAsync();
            var page = JsonSerializer.Deserialize<SpotifyPagingObject<PlaylistTrack>>(json);

            if (page?.Items != null)
            {
                allTracks.AddRange(page.Items);
                // --- YENİ LOGLAMA ---
                Console.WriteLine($"<=== Sayfa {pageCounter}: {page.Items.Count} şarkı eklendi. Toplam: {allTracks.Count}");
            }

            nextUrl = page?.Next; 
            pageCounter++;
        }

        Console.WriteLine($"--- BİTTİ: '{playlistId}' ID'li playlist için toplam {allTracks.Count} şarkı çekildi ---");

        return new SpotifyPagingObject<PlaylistTrack>
        {
            Items = allTracks,
            Total = allTracks.Count
        };
    }

    public async Task<List<Artist>?> GetSeveralArtistsAsync(List<string> artistIds, string accessToken)
    {
        if (artistIds == null || !artistIds.Any())
        {
            return new List<Artist>();
        }
    
        var allArtists = new List<Artist>();
        const int batchSize = 50; // Spotify API limit

        // We process the artist IDs in chunks of 50.
        for (int i = 0; i < artistIds.Count; i += batchSize)
        {
            // Take a batch of up to 50 artist IDs.
            var currentBatchIds = artistIds.Skip(i).Take(batchSize).ToList();
            if (!currentBatchIds.Any()) continue;

            var idsToRequest = string.Join(",", currentBatchIds);
        
            var request = new HttpRequestMessage(HttpMethod.Get, $"https://api.spotify.com/v1/artists?ids={idsToRequest}");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            var response = await _httpClient.SendAsync(request);
        
            // If any batch fails, we can either stop or just skip it.
            // For robustness, we'll log the error and continue with the next batch.
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                System.Console.WriteLine($"--- SPOTIFY /artists BATCH ERROR ---: {errorContent}");
                continue; // Skip this failed batch
            }

            var json = await response.Content.ReadAsStringAsync();
            var artistsResponse = JsonSerializer.Deserialize<ArtistsResponse>(json);
        
            if (artistsResponse?.Artists != null)
            {
                allArtists.AddRange(artistsResponse.Artists);
            }
        }

        return allArtists;
    }
    
    public async Task<UserQueue?> GetUserQueueAsync(string accessToken)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, $"https://api.spotify.com/v1/me/player/queue");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        var response = await _httpClient.SendAsync(request);
        var responseBody = await response.Content.ReadAsStringAsync();

        // GÜNCELLEME: Detaylı Hata Ayıklama Logu
        System.Console.WriteLine($"--- SPOTIFY /queue YANITI ---");
        System.Console.WriteLine($"Durum Kodu: {(int)response.StatusCode} ({response.ReasonPhrase})");
        System.Console.WriteLine($"Yanıt İçeriği: {responseBody}");
        System.Console.WriteLine($"--- YANIT SONU ---");

        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        // Yanıt boş değilse deserialize etmeyi dene.
        if (string.IsNullOrEmpty(responseBody))
        {
            return null;
        }
        
        return JsonSerializer.Deserialize<UserQueue>(responseBody);
    }
}
