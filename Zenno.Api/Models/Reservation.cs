using System.ComponentModel.DataAnnotations;

namespace Zenno.Api.Models;

public class Reservation
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; }

    public int RoomId { get; set; }

    public DateTime FromDate { get; set; }

    public DateTime ToDate { get; set; }

    public Room Room { get; set; }

    public string Status { get; set; } = "Pending";
}