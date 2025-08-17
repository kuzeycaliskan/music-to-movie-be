using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Music2Movie.Models;

namespace Music2Movie.Services;

public class SpotifyAuthService(IConfiguration config, IHttpClientFactory factory) : ISpotifyAuthService
{
    private readonly HttpClient _httpClient = factory.CreateClient();

    public async Task<SpotifyAuthResponse?> GetAccessTokenAsync(string code) // Dönüş tipini nullable (?) yapıyoruz
    {
        var clientId = config["Spotify:ClientId"];
        var clientSecret = config["Spotify:ClientSecret"];
        var redirectUri = config["Spotify:RedirectUri"];

        var authHeader = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{clientId}:{clientSecret}"));

        var request = new HttpRequestMessage(HttpMethod.Post, "https://accounts.spotify.com/api/token");
        request.Headers.Authorization = new AuthenticationHeaderValue("Basic", authHeader);
        request.Content = new FormUrlEncodedContent(new[]
        {
            new KeyValuePair<string, string>("grant_type", "authorization_code"),
            new KeyValuePair<string, string>("code", code),
            new KeyValuePair<string, string>("redirect_uri", redirectUri),
        });

        // --- HATA AYIKLAMA KODU BAŞLANGICI ---

        var response = await _httpClient.SendAsync(request);

        // Yanıt başarılı mı diye kontrol edelim
        if (response.IsSuccessStatusCode)
        {
            // Başarılıysa, her zamanki gibi token'ı alıp döndürelim
            var responseString = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"[SPOTIFY BAŞARILI YANIT]: {responseString}"); // Başarılı yanıtı da görelim
            var token = JsonSerializer.Deserialize<SpotifyAuthResponse>(responseString);
            return token;
        }
        else
        {
            // Başarısızsa, programı çökertmek yerine hatayı konsola yazdıralım
            var errorContent = await response.Content.ReadAsStringAsync();
            Console.WriteLine("\n--- SPOTIFY API HATASI ---");
            Console.WriteLine($"HTTP Durum Kodu: {(int)response.StatusCode} ({response.ReasonPhrase})");
            Console.WriteLine($"Gelen Hata Mesajı: {errorContent}");
            Console.WriteLine("--- HATA SONU ---\n");
            
            // Hata durumunda null döndürelim
            return null;
        }
        // --- HATA AYIKLAMA KODU SONU ---
    }
}