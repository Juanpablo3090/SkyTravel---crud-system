using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace SkyTravelApp.Models
{
    public enum FlightStatus { Scheduled, InFlight, Finished, Cancelled }

    public class Flight
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Code { get; set; } // Just to make you know this is Unique
        public string Origin { get; set; }
        public string Destination { get; set; }
        public DateTime Departure { get; set; }
        public DateTime Arrival { get; set; }
        public int TotalSeats { get; set; }
        public int AvailableSeats { get; set; }
        public FlightStatus Status { get; set; }
        public List<Reservation> Reservations { get; set; } = new();
    }
}
