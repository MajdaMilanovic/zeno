using System.ComponentModel.DataAnnotations;

namespace Zenno.Api.DTOs;

public class CreateReviewDto
{
    [Required]
    public int RoomId { get; set; }

    [Range(1, 5)]
    public int Rating { get; set; }

    [Required]
    public string Comment { get; set; } = string.Empty;
}
