using System.Text.Json.Serialization;
using System.Collections.Generic;

namespace Music2Movie.Models;

public class SpotifyImage
{
    [JsonPropertyName("url")]
    public string Url { get; set; }
}

public class SpotifyFollowers
{
    [JsonPropertyName("total")]
    public int Total { get; set; }
}

public class SpotifyExternalUrls
{
    [JsonPropertyName("spotify")]
    public string Spotify { get; set; }
}

// Ana profil modeli
public class SpotifyUserProfile
{
    [JsonPropertyName("display_name")]
    public string DisplayName { get; set; }
    
    [JsonPropertyName("id")]
    public string Id { get; set; }
    
    [JsonPropertyName("email")]
    public string Email { get; set; }
    
    [JsonPropertyName("country")]
    public string Country { get; set; }
    
    [JsonPropertyName("product")]
    public string Product { get; set; }
    
    [JsonPropertyName("images")]
    public List<SpotifyImage> Images { get; set; }
    
    [JsonPropertyName("followers")]
    public SpotifyFollowers Followers { get; set; }
    
    [JsonPropertyName("external_urls")]
    public SpotifyExternalUrls ExternalUrls { get; set; }
}