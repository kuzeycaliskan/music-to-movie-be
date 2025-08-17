using Music2Movie.Models;

namespace Music2Movie.Services;

public interface ISpotifyAuthService
{
    Task<SpotifyAuthResponse> GetAccessTokenAsync(string code);
}