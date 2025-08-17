using Music2Movie.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Music2Movie.Services;

/// <summary>
/// Spotify'ın Web API'si ile doğrudan iletişim kuran servisler için sözleşme.
/// </summary>
public interface ISpotifyApiService
{
    /// <summary>
    /// Mevcut kullanıcının profil bilgilerini alır.
    /// </summary>
    Task<SpotifyUserProfile?> GetUserProfileAsync(string accessToken);

    /// <summary>
    /// Mevcut kullanıcının çalma listelerini alır.
    /// </summary>
    Task<SpotifyPagingObject<Playlist>?> GetUserPlaylistsAsync(string accessToken);

    /// <summary>
    /// Belirli bir çalma listesindeki şarkıları alır.
    /// </summary>
    Task<SpotifyPagingObject<PlaylistTrack>?> GetPlaylistTracksAsync(string playlistId, string accessToken);

    /// <summary>
    /// ID'leri verilen birden fazla sanatçının detaylarını alır.
    /// </summary>
    Task<List<Artist>?> GetSeveralArtistsAsync(List<string> artistIds, string accessToken);
    
    Task<UserQueue?> GetUserQueueAsync(string accessToken);
}