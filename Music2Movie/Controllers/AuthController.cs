using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Music2Movie.Services;

namespace Music2Movie.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(ISpotifyAuthService spotifyAuthService, ISpotifyApiService spotifyApiService) : ControllerBase
{
    
    [AllowAnonymous]
    [HttpPost("token")]
    public async Task<IActionResult> GetToken([FromBody] CodeRequest codeRequest)
    {
        var token = await spotifyAuthService.GetAccessTokenAsync(codeRequest.Code);
        
        // Eğer token null gelirse, bu da bir "Bad Request" durumudur.
        if (token == null)
        {
            return BadRequest(new { error = "Failed to retrieve token from Spotify." });
        }

        return Ok(token);
    }
    
    [HttpGet("validate-token")]
    public async Task<IActionResult> ValidateToken([FromHeader(Name = "Authorization")] string authorization)
    {
        try
        {
            var accessToken = authorization.Substring("Bearer ".Length).Trim();
            // Spotify'a en basit isteği atarak token'ı test et
            var userProfile = await spotifyApiService.GetUserProfileAsync(accessToken);
            System.Console.WriteLine($"userProfile response in validateToken function {JsonSerializer.Serialize(userProfile)}");
            // Eğer userProfile null ise (yani Spotify 401 gibi bir hata döndürdüyse),
            // bu durum catch bloğunda yakalanacak. Buraya ulaşıyorsak token geçerlidir.
            if (userProfile == null || string.IsNullOrEmpty(userProfile.Id))
            {
                // This case might happen if Spotify returns 200 OK but with an empty body.
                return Unauthorized(new { isValid = false, message = "Token validation failed." });
            }

            return Ok(new { isValid = true });
        }
        catch (Exception)
        {
            // If GetUserProfileAsync throws any exception (like a 401 which becomes HttpRequestException),
            // it means the token is invalid.
            return Unauthorized(new { isValid = false });
        }
    }
}


public class CodeRequest
{
    public string Code { get; set; }
}