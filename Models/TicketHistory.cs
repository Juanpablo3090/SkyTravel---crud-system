using System;
using System.ComponentModel.DataAnnotations;

namespace SkyTravelApp.Models
{
    public class TicketHistory
    {
        [Key]
        public int Id { get; set; }
        public int ReservationId { get; set; }
        public Reservation Reservation { get; set; }
        public DateTime GeneratedAt { get; set; }
        public string Status { get; set; } // Can output generating or error
        public string ErrorMessage { get; set; }
    }
}
