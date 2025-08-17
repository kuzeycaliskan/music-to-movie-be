using System.Text.Json.Serialization;
using System.Collections.Generic;

namespace Music2Movie.Models;

// Bu dosya, Spotify API'sinden gelen sayfalama yapısını temsil eden
// genel (generic) bir sınıf içerir. Bu sayede çalma listeleri, şarkılar,
// albümler gibi birçok farklı türde veri için tekrar tekrar kullanılabilir.

public class SpotifyPagingObject<T>
{
    [JsonPropertyName("items")]
    public List<T> Items { get; set; }

    [JsonPropertyName("total")]
    public int Total { get; set; }
}