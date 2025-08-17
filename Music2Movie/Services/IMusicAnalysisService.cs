using System.Threading.Tasks;
using Music2Movie.Models;

namespace Music2Movie.Services;

/// <summary>
/// Spotify verilerini analiz eden iş mantığı servisleri için sözleşme.
/// </summary>
public interface IMusicAnalysisService
{
    /// <summary>
    /// Verilen bir access token ile kullanıcının müzik zevkini analiz eder.
    /// </summary>
    /// <param name="accessToken">Geçerli bir Spotify access token.</param>
    /// <returns>Analiz sonuçlarını içeren bir AnalysisResult nesnesi.</returns>
    Task<AnalysisResult?> PerformPlaylistAnalysisAsync(string accessToken);
    
    Task<AnalysisResult?> PerformQueueAnalysisAsync(string accessToken);
}