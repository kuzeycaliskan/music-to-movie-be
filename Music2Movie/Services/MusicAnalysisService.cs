using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Music2Movie.Models;

namespace Music2Movie.Services;

public class MusicAnalysisService : IMusicAnalysisService
{
    private readonly ISpotifyApiService _spotifyApiService;
    private readonly Dictionary<string, Artist> _artistCache = new();

    public MusicAnalysisService(ISpotifyApiService spotifyApiService)
    {
        _spotifyApiService = spotifyApiService;
    }

    public async Task<AnalysisResult?> PerformPlaylistAnalysisAsync(string accessToken)
    {
        var playlistsResponse = await _spotifyApiService.GetUserPlaylistsAsync(accessToken);
        if (playlistsResponse?.Items == null || !playlistsResponse.Items.Any()) 
        {
            return null;
        }

        var topPlaylists = playlistsResponse.Items
            .OrderByDescending(p => p.Tracks.Total)
            .Take(3)
            .ToList();

        var allArtistIds = new HashSet<string>();
        int totalTracksAnalyzed = 0;

        foreach (var playlist in topPlaylists)
        {
            var tracksResponse = await _spotifyApiService.GetPlaylistTracksAsync(playlist.Id, accessToken);
            if (tracksResponse?.Items == null) continue;

            totalTracksAnalyzed += tracksResponse.Items.Count;

            foreach (var playlistTrack in tracksResponse.Items)
            {
                if (playlistTrack.Track?.Artists != null)
                {
                    foreach (var artist in playlistTrack.Track.Artists)
                    {
                        allArtistIds.Add(artist.Id);
                    }
                }
            }
        }
        
        var dominantGenre = await GetDominantGenreForArtists(allArtistIds.ToList(), accessToken);

        return new AnalysisResult
        {
            DominantGenre = dominantGenre,
            SourcePlaylists = topPlaylists,
            SourceTracks = null, // Bu analizde bu alan boş.
            UniqueArtistCount = allArtistIds.Count,
            TotalTracksAnalyzed = totalTracksAnalyzed
        };
    }

    public async Task<AnalysisResult?> PerformQueueAnalysisAsync(string accessToken)
    {
        var userQueue = await _spotifyApiService.GetUserQueueAsync(accessToken);
        
        // GÜNCELLEME: Eğer sıra boşsa, null yerine boş bir analiz sonucu döndür.
        if (userQueue == null || (userQueue.CurrentlyPlaying == null && (userQueue.Queue == null || !userQueue.Queue.Any())))
        {
            // Bu, frontend'e "Analiz yapıldı ama veri bulunamadı" demenin doğru yoludur.
            return new AnalysisResult 
            { 
                DominantGenre = "unknown", 
                SourceTracks = new List<Track>(), 
                TotalTracksAnalyzed = 0, 
                UniqueArtistCount = 0 
            };
        }

        var allTracksInQueue = new List<Track>();
        if (userQueue.CurrentlyPlaying != null) allTracksInQueue.Add(userQueue.CurrentlyPlaying);
        if (userQueue.Queue != null) allTracksInQueue.AddRange(userQueue.Queue);

        var allArtistIds = allTracksInQueue
            .Where(t => t?.Artists != null)
            .SelectMany(t => t.Artists)
            .Select(a => a.Id)
            .ToHashSet();

        var dominantGenre = await GetDominantGenreForArtists(allArtistIds.ToList(), accessToken);

        return new AnalysisResult
        {
            DominantGenre = dominantGenre,
            SourcePlaylists = null,
            SourceTracks = allTracksInQueue,
            UniqueArtistCount = allArtistIds.Count,
            TotalTracksAnalyzed = allTracksInQueue.Count
        };
    }

    private async Task<string> GetDominantGenreForArtists(List<string> artistIds, string accessToken)
    {
        var nonCachedArtistIds = artistIds.Where(id => !_artistCache.ContainsKey(id)).ToList();
        if (nonCachedArtistIds.Any())
        {
            var artistsDetails = await _spotifyApiService.GetSeveralArtistsAsync(nonCachedArtistIds, accessToken);
            if (artistsDetails != null)
            {
                foreach (var artist in artistsDetails)
                {
                    _artistCache[artist.Id] = artist;
                }
            }
        }

        var allGenres = artistIds
            .Select(id => _artistCache.TryGetValue(id, out var artist) ? artist : null)
            .Where(artist => artist?.Genres != null && artist.Genres.Any())
            .SelectMany(artist => artist.Genres)
            .ToList();

        if (!allGenres.Any()) return "unknown";

        return allGenres
            .GroupBy(genre => genre)
            .OrderByDescending(group => group.Count())
            .Select(group => group.Key)
            .FirstOrDefault() ?? "unknown";
    }
}