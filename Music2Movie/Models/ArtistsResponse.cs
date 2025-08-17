using System.Collections.Generic;
using System.Text.Json.Serialization;
using Music2Movie.Models;

namespace Music2Movie.Models;

// Bu sınıfın tek görevi, Spotify'ın /v1/artists endpoint'inden dönen
// { "artists": [...] } şeklindeki ana nesneyi karşılamaktır.
public class ArtistsResponse
{
    [JsonPropertyName("artists")]
    public List<Artist> Artists { get; set; }
}