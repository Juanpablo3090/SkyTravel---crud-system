using System;
using SkyTravelApp.Data;
using SkyTravelApp.Services;
using SkyTravelApp.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.IO;

namespace SkyTravelApp
{
    class Program
    {
        static void Main(string[] args)
        {
            var builder = Host.CreateDefaultBuilder(args)
                .ConfigureAppConfiguration((hostingContext, config) =>
                {
                    config.SetBasePath(Directory.GetCurrentDirectory());
                    config.AddJsonFile("appsettings.json", optional: true);
                })
                .ConfigureServices((context, services) =>
                {
                    var configuration = context.Configuration;
                    // Configure DbContext - user should edit provider in appsettings.json
                    var provider = configuration["Database:Provider"] ?? "InMemory";
                    if (provider == "MySql")
                    {
                        var cs = configuration.GetConnectionString("MySql");
                        services.AddDbContext<AppDbContext>(options =>
                            Microsoft.EntityFrameworkCore.UseMySql(options, cs, new MySqlConnector.MySqlServerVersion(new Version(8,0,29))));
                    }
                    else if (provider == "Postgres")
                    {
                        var cs = configuration.GetConnectionString("Postgres");
                        services.AddDbContext<AppDbContext>(options =>
                            Microsoft.EntityFrameworkCore.UseNpgsql(options, cs));
                    }
                    else
                    {
                        // In-memory 
                        services.AddDbContext<AppDbContext>(options =>
                            options.UseInMemoryDatabase("SkyTravelDb"));
                    }

                    services.AddScoped<FlightService>();
                    services.AddScoped<PassengerService>();
                    services.AddScoped<ReservationService>();
                    services.AddScoped<PdfService>();
                })
                .Build();

            using var scope = builder.Services.CreateScope();
            var services = scope.ServiceProvider;

            var flightService = services.GetRequiredService<FlightService>();
            var passengerService = services.GetRequiredService<PassengerService>();
            var reservationService = services.GetRequiredService<ReservationService>();
            var pdfService = services.GetRequiredService<PdfService>();

            Console.WriteLine("SKYTRAVEL - Demo de consola");
            Console.WriteLine("Se han inicializado los servicios. (Este es un esqueleto de ejemplo.)");

            // create flights, passengers and reservation flow
            try
            {
                var flight = new Flight
                {
                    Code = "ST-045",
                    Origin = "Bogotá",
                    Destination = "Medellín",
                    Departure = DateTime.UtcNow.AddDays(10),
                    Arrival = DateTime.UtcNow.AddDays(10).AddHours(1),
                    TotalSeats = 150,
                    AvailableSeats = 150,
                    Status = FlightStatus.Scheduled
                };
                flightService.CreateFlight(flight);

                var passenger = new Passenger
                {
                    FullName = "Juan Pérez",
                    DocumentNumber = "123456789",
                    Phone = "3000000000",
                    Email = "juan.perez@example.com"
                };
                passengerService.CreatePassenger(passenger);

                var reservation = reservationService.CreateReservation(passenger.DocumentNumber, flight.Code);
                if (reservation != null)
                {
                    pdfService.GenerateTicketPdf(reservation);
                    Console.WriteLine($"Reserva creada. Código: {reservation.ReservationCode}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error en demo: " + ex.Message);
            }

            Console.WriteLine("Demo finalizada.");
        }
    }
}
