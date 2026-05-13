using System.ComponentModel.DataAnnotations;

public class EventCreateVM
{
    [Required] public string Title { get; set; }
    public string Description { get; set; }
    [Required] public DateTime Date { get; set; }
    [Required] public string Location { get; set; }
    [Required] public decimal Price { get; set; }
    [Required] public int AvailableSeats { get; set; }
    public string? ImageUrl { get; set; }
}