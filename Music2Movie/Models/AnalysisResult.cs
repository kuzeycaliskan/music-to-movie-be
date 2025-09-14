using System.Collections.Generic;
using Music2Movie.Models;

namespace Music2Movie.Models;

/// <summary>
/// Müzik analizi sonucunda frontend'e gönderilecek verileri temsil eder.
/// </summary>
public class AnalysisResult
{
    /// <summary>
    /// Kullanıcının müzik zevkini en iyi yansıtan, en sık rastlanan tür.
    /// </summary>
    public string DominantGenre { get; set; }

    /// <summary>
    /// Analizde kullanılan, en çok şarkıya sahip ilk 3 çalma listesi.
    /// </summary>
    public List<Playlist>? SourcePlaylists { get; set; }

    // YENİ ÖZELLİK: Bu, şarkı sırası analizinde doldurulacak.
    public List<Track>? SourceTracks { get; set; }
    
    /// <summary>
    /// Analiz sırasında karşılaşılan toplam benzersiz sanatçı sayısı.
    /// </summary>
    public int UniqueArtistCount { get; set; }
    
    /// <summary>
    /// Analiz sırasında incelenen toplam şarkı sayısı.
    /// </summary>
    public int TotalTracksAnalyzed { get; set; }
    
    // This will hold the actual list of artists found.
    public List<ArtistSimple>? UniqueArtists { get; set; } 

}