using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Music2Movie.Models;

public class UserQueue
{
    [JsonPropertyName("currently_playing")]
    public Track CurrentlyPlaying { get; set; }

    [JsonPropertyName("queue")]
    public List<Track> Queue { get; set; }
}