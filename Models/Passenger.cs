using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace SkyTravelApp.Models
{
    public class Passenger
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string FullName { get; set; }
        [Required]
        public string DocumentNumber { get; set; }  // Just to make you know this is Unique
        public string Phone { get; set; }
        public string Email { get; set; }
        public List<Reservation> Reservations { get; set; } = new();
    }
}
