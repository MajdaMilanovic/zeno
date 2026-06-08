using Microsoft.EntityFrameworkCore;
using Zenno.Api.Data;
using Zenno.Api.DTOs;
using Zenno.Api.Models;

namespace Zenno.Api.Services;

public class ReservationService : IReservationService
{
    private static readonly HashSet<string> ActiveStatuses = new(StringComparer.OrdinalIgnoreCase)
    {
        ReservationStatus.Pending.ToString(),
        ReservationStatus.Approved.ToString()
    };

    private static readonly HashSet<string> AllowedStatuses = new(StringComparer.OrdinalIgnoreCase)
    {
        ReservationStatus.Pending.ToString(),
        ReservationStatus.Approved.ToString(),
        ReservationStatus.Rejected.ToString(),
        ReservationStatus.Cancelled.ToString()
    };

    private readonly ApplicationDbContext _context;
    private readonly RabbitMqPublisher _publisher;

    public ReservationService(ApplicationDbContext context, RabbitMqPublisher publisher)
    {
        _context = context;
        _publisher = publisher;
    }

    public async Task<Reservation> CreateAsync(string userId, CreateReservationDto dto)
    {
        if (string.IsNullOrWhiteSpace(userId))
            throw new UnauthorizedAccessException("User is not authenticated.");

        if (dto.FromDate >= dto.ToDate)
            throw new InvalidOperationException("Invalid date range");

        if (dto.FromDate.Date < DateTime.UtcNow.Date)
            throw new InvalidOperationException("FromDate cannot be in the past");

        var minimumNights = (dto.ToDate.Date - dto.FromDate.Date).TotalDays;
        if (minimumNights < 1)
            throw new InvalidOperationException("Minimum stay is 1 night");

        var roomExists = await _context.Rooms.AnyAsync(r => r.Id == dto.RoomId);
        if (!roomExists)
            throw new InvalidOperationException("Room does not exist");

        var strategy = _context.Database.CreateExecutionStrategy();

        var reservation = await strategy.ExecuteAsync(async () =>
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);

            var isBooked = await _context.Reservations.AnyAsync(r =>
                r.RoomId == dto.RoomId &&
                ActiveStatuses.Contains(r.Status) &&
                dto.FromDate < r.ToDate &&
                dto.ToDate > r.FromDate);

            if (isBooked)
                throw new InvalidOperationException("Room is already booked for selected dates");

            var reservation = new Reservation
            {
                UserId = userId,
                RoomId = dto.RoomId,
                FromDate = dto.FromDate,
                ToDate = dto.ToDate,
                Status = ReservationStatus.Pending.ToString()
            };

            _context.Reservations.Add(reservation);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return reservation;
        });

        try
        {
            _publisher.PublishReservation(new ReservationMessageDto
            {
                ReservationId = reservation.Id
            });
        }
        catch (Exception)
        {
            // TODO: log publish failure
        }

        return reservation;
    }

    public async Task<Reservation> CancelAsync(string userId, int reservationId)
    {
        if (string.IsNullOrWhiteSpace(userId))
            throw new UnauthorizedAccessException("User is not authenticated.");

        var reservation = await _context.Reservations.FindAsync(reservationId);
        if (reservation == null)
            throw new KeyNotFoundException("Reservation not found");

        if (!string.Equals(reservation.UserId, userId, StringComparison.Ordinal))
            throw new UnauthorizedAccessException("Cannot cancel reservation owned by another user.");

        if (string.Equals(reservation.Status, ReservationStatus.Cancelled.ToString(), StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Reservation is already cancelled");

        if (reservation.FromDate <= DateTime.UtcNow)
            throw new InvalidOperationException("Cannot cancel past or ongoing reservations");

        reservation.Status = ReservationStatus.Cancelled.ToString();
        await _context.SaveChangesAsync();

        return reservation;
    }

    public async Task<Reservation> UpdateStatusAsync(int reservationId, string status)
    {
        var normalizedStatus = status?.Trim();
        if (string.IsNullOrWhiteSpace(normalizedStatus) || !AllowedStatuses.Contains(normalizedStatus))
            throw new InvalidOperationException("Invalid status. Allowed: Pending, Approved, Rejected, Cancelled");

        var reservation = await _context.Reservations.FindAsync(reservationId);
        if (reservation == null)
            throw new KeyNotFoundException("Reservation not found");

        var currentStatus = ParseStatus(reservation.Status);
        var nextStatus = ParseStatus(normalizedStatus);

        if (!IsValidTransition(currentStatus, nextStatus))
            throw new InvalidOperationException($"Invalid status transition: {currentStatus} -> {nextStatus}");

        reservation.Status = nextStatus.ToString();
        await _context.SaveChangesAsync();

        return reservation;
    }

    public async Task<List<Reservation>> GetAllAsync()
    {
        return await _context.Reservations
            .AsNoTracking()
            .Include(r => r.Room)
            .OrderByDescending(r => r.Id)
            .ToListAsync();
    }

    public async Task<List<Reservation>> GetMyAsync(string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
            throw new UnauthorizedAccessException("User is not authenticated.");

        return await _context.Reservations
            .AsNoTracking()
            .Include(r => r.Room)
            .Where(r => r.UserId == userId)
            .ToListAsync();
    }

    private static ReservationStatus ParseStatus(string status)
    {
        if (Enum.TryParse<ReservationStatus>(status, true, out var parsed))
            return parsed;

        throw new InvalidOperationException($"Unknown reservation status: {status}");
    }

    private static bool IsValidTransition(ReservationStatus current, ReservationStatus next)
    {
        return (current, next) switch
        {
            (ReservationStatus.Pending, ReservationStatus.Approved) => true,
            (ReservationStatus.Pending, ReservationStatus.Rejected) => true,
            (ReservationStatus.Approved, ReservationStatus.Cancelled) => true,
            (ReservationStatus.Rejected, ReservationStatus.Cancelled) => true,
            _ => false
        };
    }
}
