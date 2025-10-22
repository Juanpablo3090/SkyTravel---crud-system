using System;
using System.Linq;
using SkyTravelApp.Data;
using SkyTravelApp.Models;
using System.Collections.Generic;

namespace SkyTravelApp.Services
{
    public class FlightService
    {
        private readonly AppDbContext _db;
        public FlightService(AppDbContext db) => _db = db;

        public Flight CreateFlight(Flight flight)
        {
            // a validation that checks if it's duplicated
            if (_db.Flights.Any(f => f.Code == flight.Code))
                throw new Exception("Código de vuelo ya existe.");
            _db.Flights.Add(flight);
            _db.SaveChanges();
            return flight;
        }

        public IEnumerable<Flight> GetAll() => _db.Flights.ToList();

        public Flight GetByCode(string code) => _db.Flights.FirstOrDefault(f => f.Code == code);

        public void UpdateFlight(Flight flight)
        {
            var existing = _db.Flights.Find(flight.Id) ?? throw new Exception("Vuelo no encontrado");
            existing.Origin = flight.Origin;
            existing.Destination = flight.Destination;
            existing.Departure = flight.Departure;
            existing.Arrival = flight.Arrival;
            existing.TotalSeats = flight.TotalSeats;
            existing.AvailableSeats = flight.AvailableSeats;
            existing.Status = flight.Status;
            _db.SaveChanges();
        }
    }
}
