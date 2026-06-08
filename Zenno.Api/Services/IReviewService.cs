using Zenno.Api.DTOs;
using Zenno.Api.Models;

namespace Zenno.Api.Services;

public interface IReviewService
{
    Task<Review> CreateAsync(string userId, CreateReviewDto dto);
    Task<List<Review>> GetByRoomAsync(int roomId);
    Task<List<Room>> GetRecommendationsAsync();
}
