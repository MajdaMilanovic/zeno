using System.ComponentModel.DataAnnotations;

namespace Zenno.Api.DTOs;

public class CreateReservationDto
{
    [Required]
    public int RoomId { get; set; }

    [Required]
    public DateTime FromDate { get; set; }

    [Required]
    public DateTime ToDate { get; set; }
}
