// Bu dosya, bir şarkıyı ve içindeki temel sanatçı bilgisini temsil eder.

using System.Text.Json.Serialization;
using System.Collections.Generic;

namespace Music2Movie.Models;

// Bir şarkının içindeki sanatçı listesi için daha basit bir model.
public class ArtistSimple
{
    [JsonPropertyName("id")]
    public string Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; }
    
    [JsonPropertyName("images")]
    public List<ArtistImage>? Images { get; set; } 
}

public class ArtistImage
{
    [JsonPropertyName("url")]
    public string? Url { get; set; } // Nullable yapalım
    [JsonPropertyName("height")]
    public int? Height { get; set; }
    [JsonPropertyName("width")]
    public int? Width { get; set; }
}

// Bir çalma listesinden gelen her bir şarkı objesi.
public class PlaylistTrack
{
    [JsonPropertyName("track")]
    public Track Track { get; set; }
}

// Tam bir şarkı modeli.
public class Track
{
    [JsonPropertyName("id")]
    public string Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; }

    [JsonPropertyName("artists")]
    public List<ArtistSimple> Artists { get; set; }
}