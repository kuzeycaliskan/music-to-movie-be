using System.Collections.Generic;
using System.Threading.Tasks;
using Music2Movie.Models;

namespace Music2Movie.Services;

/// <summary>
/// Film öneri modelleriyle iletişim kuran servisler için sözleşme.
/// </summary>
public interface IMovieRecommendationService
{
    /// <summary>
    /// Verilen bir müzik türüne göre film önerileri alır.
    /// </summary>
    /// <param name="genre">Analiz edilmiş baskın müzik türü.</param>
    /// <returns>Film önerilerinin bir listesi.</returns>
    Task<List<MovieRecommendation>> GetRecommendationsAsync(string genre);
}