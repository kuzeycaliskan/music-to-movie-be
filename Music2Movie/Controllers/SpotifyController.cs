using System;
using System.Net;
using System.Net.Http; // Required for HttpRequestException and HttpStatusCode
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Music2Movie.Services;

namespace Music2Movie.Controllers;

[ApiController]
[Route("api/spotify")]
public class SpotifyController(ISpotifyApiService spotifyApiService) : ControllerBase
{
    [HttpGet("profile")]
    public async Task<IActionResult> GetProfile([FromQuery] string token)
    {
        try
        {
            var userProfile = await spotifyApiService.GetUserProfileAsync(token);
            return Ok(userProfile);
        }
        catch (HttpRequestException ex)
        {
            if (ex.StatusCode == HttpStatusCode.Unauthorized) // 401
            {
                System.Console.WriteLine($"--- SpotifyController getProfile unauthorized ---");
                return Unauthorized("Token is expired or invalid.");
            }
            return StatusCode(500, $"Spotify API error: {ex.Message}");
        }
    }
}