using System;
using System.Linq;
using SkyTravelApp.Data;
using SkyTravelApp.Models;
using System.Collections.Generic;

namespace SkyTravelApp.Services
{
    public class PassengerService
    {
        private readonly AppDbContext _db;
        public PassengerService(AppDbContext db) => _db = db;

        public Passenger CreatePassenger(Passenger p)
        {
            if (_db.Passengers.Any(x => x.DocumentNumber == p.DocumentNumber))
                throw new Exception("Documento ya registrado.");
            _db.Passengers.Add(p);
            _db.SaveChanges();
            return p;
        }

        public IEnumerable<Passenger> GetAll() => _db.Passengers.ToList();

        public Passenger GetByDocument(string document) => _db.Passengers.FirstOrDefault(p => p.DocumentNumber == document);
    }
}
