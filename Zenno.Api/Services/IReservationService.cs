using Zenno.Api.DTOs;
using Zenno.Api.Models;

namespace Zenno.Api.Services;

public interface IReservationService
{
    Task<Reservation> CreateAsync(string userId, CreateReservationDto dto);
    Task<Reservation> CancelAsync(string userId, int reservationId);
    Task<Reservation> UpdateStatusAsync(int reservationId, string status);
    Task<List<Reservation>> GetAllAsync();
    Task<List<Reservation>> GetMyAsync(string userId);
}
