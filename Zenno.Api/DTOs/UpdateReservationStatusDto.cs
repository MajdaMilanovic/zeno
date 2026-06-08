using System.ComponentModel.DataAnnotations;

namespace Zenno.Api.DTOs;

public class UpdateReservationStatusDto
{
    [Required]
    public string Status { get; set; } = string.Empty;
}
