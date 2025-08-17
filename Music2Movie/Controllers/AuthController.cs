using Microsoft.AspNetCore.Mvc;
using Music2Movie.Services;

namespace Music2Movie.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(ISpotifyAuthService spotifyAuthService) : ControllerBase
{
    [HttpPost("token")]
    public async Task<IActionResult> GetToken([FromBody] CodeRequest codeRequest)
    {
        var token = await spotifyAuthService.GetAccessTokenAsync(codeRequest.Code);
        return Ok(token);
    }
}


public class CodeRequest
{
    public string Code { get; set; }
}