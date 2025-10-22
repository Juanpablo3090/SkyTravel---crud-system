using System;
using System.ComponentModel.DataAnnotations;

namespace SkyTravelApp.Models
{
    public enum ReservationStatus { Active, Cancelled, Completed }

    public class Reservation
    {
        [Key]
        public int Id { get; set; }
        public string ReservationCode { get; set; }
        public int FlightId { get; set; }
        public Flight Flight { get; set; }
        public int PassengerId { get; set; }
        public Passenger Passenger { get; set; }
        public DateTime CreatedAt { get; set; }
        public ReservationStatus Status { get; set; }
        public string AssignedSeat { get; set; }
    }
}
