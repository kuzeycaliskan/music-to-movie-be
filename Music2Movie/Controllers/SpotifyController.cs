using Microsoft.AspNetCore.Mvc;
using Music2Movie.Services;

namespace Music2Movie.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SpotifyController(ISpotifyApiService spotifyApiService) : ControllerBase
{
    [HttpGet("profile")]
    public async Task<IActionResult> GetProfile([FromQuery] string token)
    {
        var profile = await spotifyApiService.GetUserProfileAsync(token);
        return Ok(profile);
    }
}
