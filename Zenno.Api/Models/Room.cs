using System.ComponentModel.DataAnnotations;

namespace Zenno.Api.Models;

public class Room
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; }

    public decimal PricePerNight { get; set; }

    public int Capacity { get; set; }

    public string? Description { get; set; }
}