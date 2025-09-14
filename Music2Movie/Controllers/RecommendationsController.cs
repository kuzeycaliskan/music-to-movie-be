using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Music2Movie.Services;

namespace Music2Movie.Controllers;

[ApiController]
[Route("api/recommendations")]
public class RecommendationsController(IMovieRecommendationService recommendationService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetMovieRecommendations([FromQuery] string genre)
    {
        if (string.IsNullOrEmpty(genre))
        {
            return BadRequest("Genre parameter is required.");
        }

        var recommendations = await recommendationService.GetRecommendationsAsync(genre);
        
        return Ok(recommendations);
    }
}