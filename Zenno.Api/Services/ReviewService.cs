using Microsoft.EntityFrameworkCore;
using Zenno.Api.Data;
using Zenno.Api.DTOs;
using Zenno.Api.Models;

namespace Zenno.Api.Services;

public class ReviewService : IReviewService
{
    private readonly ApplicationDbContext _context;

    public ReviewService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Review> CreateAsync(string userId, CreateReviewDto dto)
    {
        if (string.IsNullOrWhiteSpace(userId))
            throw new UnauthorizedAccessException("User is not authenticated.");

        if (dto.Rating < 1 || dto.Rating > 5)
            throw new InvalidOperationException("Rating must be between 1 and 5.");

        if (string.IsNullOrWhiteSpace(dto.Comment))
            throw new InvalidOperationException("Comment cannot be empty.");

        var roomExists = await _context.Rooms.AnyAsync(r => r.Id == dto.RoomId);
        if (!roomExists)
            throw new KeyNotFoundException("Room not found.");

        var duplicateExists = await _context.Reviews
            .AnyAsync(r => r.UserId == userId && r.RoomId == dto.RoomId);
        if (duplicateExists)
            throw new InvalidOperationException("You have already reviewed this room.");

        var hasCompletedApprovedReservation = await _context.Reservations.AnyAsync(r =>
            r.UserId == userId &&
            r.RoomId == dto.RoomId &&
            r.Status == ReservationStatus.Approved.ToString() &&
            r.ToDate < DateTime.UtcNow);

        if (!hasCompletedApprovedReservation)
            throw new InvalidOperationException("You can review a room only after an approved completed reservation.");

        var review = new Review
        {
            UserId = userId,
            RoomId = dto.RoomId,
            Rating = dto.Rating,
            Comment = dto.Comment.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        _context.Reviews.Add(review);
        await _context.SaveChangesAsync();

        return review;
    }

    public async Task<List<Review>> GetByRoomAsync(int roomId)
    {
        var roomExists = await _context.Rooms.AnyAsync(r => r.Id == roomId);
        if (!roomExists)
            throw new KeyNotFoundException("Room not found.");

        return await _context.Reviews
            .AsNoTracking()
            .Where(r => r.RoomId == roomId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }

    public async Task<List<Room>> GetRecommendationsAsync()
    {
        if (await _context.Reviews.AnyAsync())
        {
            return await _context.Reviews
                .AsNoTracking()
                .GroupBy(r => r.RoomId)
                .Select(g => new
                {
                    RoomId = g.Key,
                    AverageRating = g.Average(r => r.Rating)
                })
                .Join(
                    _context.Rooms.AsNoTracking(),
                    reviewStats => reviewStats.RoomId,
                    room => room.Id,
                    (reviewStats, room) => new
                    {
                        Room = room,
                        reviewStats.AverageRating
                    })
                .OrderByDescending(r => r.AverageRating)
                .ThenByDescending(r => r.Room.PricePerNight)
                .Take(3)
                .Select(r => r.Room)
                .ToListAsync();
        }

        return await _context.Rooms
            .AsNoTracking()
            .OrderByDescending(r => r.PricePerNight)
            .Take(3)
            .ToListAsync();
    }
}
