// Bu dosya, bir sanatçının detaylı profilini temsil eder.
// Özellikle 'genres' (türler) listesini içerir.

using System.Text.Json.Serialization;
using System.Collections.Generic;

namespace Music2Movie.Models;

public class Artist
{
    [JsonPropertyName("id")]
    public string Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; }

    // Bir sanatçının birden fazla veya hiç türü olmayabilir.
    [JsonPropertyName("genres")]
    public List<string> Genres { get; set; }

    [JsonPropertyName("images")]
    public List<SpotifyImage> Images { get; set; }

    [JsonPropertyName("popularity")]
    public int Popularity { get; set; }
}