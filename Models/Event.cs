using System.ComponentModel.DataAnnotations;

namespace OnlineTicketSales.Models
{
    public class Event
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Başlıq tələb olunur")]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        [Required]
        public DateTime Date { get; set; }

        [Required]
        public string Location { get; set; } = string.Empty;

        [Required]
        [Range(0.01, 10000)]
        public decimal Price { get; set; }

        [Required]
        [Range(1, 10000)]
        public int AvailableSeats { get; set; }

        public string? ImageUrl { get; set; }

        public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
    }
}