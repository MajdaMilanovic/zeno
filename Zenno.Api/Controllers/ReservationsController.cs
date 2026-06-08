using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Zenno.Api.DTOs;
using Zenno.Api.Services;

namespace Zenno.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationsController : ControllerBase
{
    private readonly IReservationService _reservationService;

    public ReservationsController(IReservationService reservationService)
    {
        _reservationService = reservationService;
    }

    // CREATE reservation (logged user)
    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create(CreateReservationDto model)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        try
        {
            var reservation = await _reservationService.CreateAsync(userId!, model);
            return Ok(reservation);
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    // GET my reservations
    [Authorize]
    [HttpGet("my")]
    public async Task<IActionResult> MyReservations()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        try
        {
            var reservations = await _reservationService.GetMyAsync(userId!);
            return Ok(reservations);
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized();
        }
    }

    // CANCEL my reservation
    [Authorize]
    [HttpPut("{id}/cancel")]
    public async Task<IActionResult> CancelMyReservation(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        try
        {
            var reservation = await _reservationService.CancelAsync(userId!, id);
            return Ok(reservation);
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    // GET all reservations (Admin only)
    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var reservations = await _reservationService.GetAllAsync();
        return Ok(reservations);
    }

    // UPDATE reservation status (Admin only)
    [Authorize(Roles = "Admin")]
    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateStatus(int id, UpdateReservationStatusDto model)
    {
        try
        {
            var reservation = await _reservationService.UpdateStatusAsync(id, model.Status);
            return Ok(reservation);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
