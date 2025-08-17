using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Music2Movie.Services;

namespace Music2Movie.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AnalysisController : ControllerBase
{
    private readonly IMusicAnalysisService _musicAnalysisService;

    public AnalysisController(IMusicAnalysisService musicAnalysisService)
    {
        _musicAnalysisService = musicAnalysisService;
    }

    [HttpGet("playlist-analysis")] 
    public async Task<IActionResult> GetPlaylistAnalysis([FromHeader(Name = "Authorization")] string authorization)
    {
        if (string.IsNullOrEmpty(authorization) || !authorization.StartsWith("Bearer "))
        {
            return Unauthorized("Authorization token is missing or invalid.");
        }
        var accessToken = authorization.Substring("Bearer ".Length).Trim();
        
        // GÜNCELLEME: Doğru metod adı çağrılıyor.
        var result = await _musicAnalysisService.PerformPlaylistAnalysisAsync(accessToken);

        if (result == null)
        {
            return NotFound("Could not perform playlist analysis.");
        }

        return Ok(result);
    }

    [HttpGet("queue-analysis")]
    public async Task<IActionResult> GetQueueAnalysis([FromHeader(Name = "Authorization")] string authorization)
    {
        if (string.IsNullOrEmpty(authorization) || !authorization.StartsWith("Bearer "))
        {
            return Unauthorized("Authorization token is missing or invalid.");
        }
        var accessToken = authorization.Substring("Bearer ".Length).Trim();

        var result = await _musicAnalysisService.PerformQueueAnalysisAsync(accessToken);
        
        // GÜNCELLEME: Artık her zaman 'Ok' yanıtı dönüyoruz, çünkü servisimiz
        // boş durumu kendisi yönetiyor.
        return Ok(result);
    }
}