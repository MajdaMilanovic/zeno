using Microsoft.AspNetCore.Mvc;
using Zenno.Api.Services;

namespace Zenno.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RecommendationsController : ControllerBase
{
    private readonly IReviewService _reviewService;

    public RecommendationsController(IReviewService reviewService)
    {
        _reviewService = reviewService;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var rooms = await _reviewService.GetRecommendationsAsync();
        return Ok(rooms);
    }
}
