using System.Text.Json.Serialization;
using System.Collections.Generic;

namespace Music2Movie.Models;

// Bu dosyada, bir çalma listesini ve ilgili alt sınıflarını tanımlıyoruz.

public class PlaylistTracksInfo
{
    [JsonPropertyName("href")]
    public string Href { get; set; }

    [JsonPropertyName("total")]
    public int Total { get; set; }
}

public class Playlist
{
    [JsonPropertyName("id")]
    public string Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; }

    [JsonPropertyName("images")]
    public List<SpotifyImage> Images { get; set; }

    [JsonPropertyName("tracks")]
    public PlaylistTracksInfo Tracks { get; set; }
}