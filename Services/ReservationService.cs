using System;
using System.Linq;
using SkyTravelApp.Data;
using SkyTravelApp.Models;
using System.Collections.Generic;

namespace SkyTravelApp.Services
{
    public class ReservationService
    {
        private readonly AppDbContext _db;
        public ReservationService(AppDbContext db) => _db = db;

        private string GenerateCode()
        {
            return Guid.NewGuid().ToString("N").Substring(0,6).ToUpper();
        }

        public Reservation CreateReservation(string passengerDocument, string flightCode)
        {
            var passenger = _db.Passengers.FirstOrDefault(p => p.DocumentNumber == passengerDocument)
                ?? throw new Exception("Pasajero no existe.");
            var flight = _db.Flights.FirstOrDefault(f => f.Code == flightCode)
                ?? throw new Exception("Vuelo no existe.");

            // The business validations
            var daysUntil = (flight.Departure - DateTime.UtcNow).TotalDays;
            if (daysUntil > 30) throw new Exception("No se pueden reservar con más de 30 días de anticipación.");
            if (flight.AvailableSeats <= 0) throw new Exception("No hay asientos disponibles.");
            if (_db.Reservations.Any(r => r.FlightId == flight.Id && r.PassengerId == passenger.Id && r.Status == ReservationStatus.Active))
                throw new Exception("El pasajero ya tiene una reserva activa para este vuelo.");

            // Assign seat
            var assignedSeat = (flight.TotalSeats - flight.AvailableSeats + 1).ToString() + "A";

            var reservation = new Reservation
            {
                ReservationCode = GenerateCode(),
                Flight = flight,
                Passenger = passenger,
                CreatedAt = DateTime.UtcNow,
                Status = ReservationStatus.Active,
                AssignedSeat = assignedSeat
            };

            flight.AvailableSeats -= 1;
            _db.Reservations.Add(reservation);
            _db.SaveChanges();
            return reservation;
        }

        public void CancelReservation(string reservationCode)
        {
            var res = _db.Reservations.FirstOrDefault(r => r.ReservationCode == reservationCode)
                ?? throw new Exception("Reserva no encontrada.");
            if (res.Status != ReservationStatus.Active) throw new Exception("Sólo reservas activas pueden cancelarse.");
            res.Status = ReservationStatus.Cancelled;
            // free the seat
            res.Flight.AvailableSeats += 1;
            _db.SaveChanges();
        }

        public void CompleteReservation(string reservationCode)
        {
            var res = _db.Reservations.FirstOrDefault(r => r.ReservationCode == reservationCode)
                ?? throw new Exception("Reserva no encontrada.");
            res.Status = ReservationStatus.Completed;
            _db.SaveChanges();
        }
    }
}
