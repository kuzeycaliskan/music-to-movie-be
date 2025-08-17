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
            return null;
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

    public async Task<SpotifyPagingObject<PlaylistTrack>?> GetPlaylistTracksAsync(string playlistId, string accessToken)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, $"https://api.spotify.com/v1/playlists/{playlistId}/tracks?limit=100");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        var response = await _httpClient.SendAsync(request);
        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync();
            System.Console.WriteLine($"--- SPOTIFY /tracks HATASI ---: {errorContent}");
            return null;
        }

        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<SpotifyPagingObject<PlaylistTrack>>(json);
    }

    public async Task<List<Artist>?> GetSeveralArtistsAsync(List<string> artistIds, string accessToken)
    {
        if (artistIds == null || !artistIds.Any())
        {
            return new List<Artist>();
        }
        
        var idsToRequest = string.Join(",", artistIds.Take(50));
        
        var request = new HttpRequestMessage(HttpMethod.Get, $"https://api.spotify.com/v1/artists?ids={idsToRequest}");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        var response = await _httpClient.SendAsync(request);
        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync();
            System.Console.WriteLine($"--- SPOTIFY /artists HATASI ---: {errorContent}");
            return null;
        }

        var json = await response.Content.ReadAsStringAsync();
        var artistsResponse = JsonSerializer.Deserialize<ArtistsResponse>(json);
        return artistsResponse?.Artists;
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
