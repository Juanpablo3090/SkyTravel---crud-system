using System;
using System.IO;
using SkyTravelApp.Data;
using SkyTravelApp.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace SkyTravelApp.Services
{
    public class PdfService
    {
        private readonly AppDbContext _db;
        public PdfService(AppDbContext db) => _db = db;

        public void GenerateTicketPdf(Reservation reservation)
        {
            try
            {
                var ticket = _db.Reservations.Find(reservation.Id);
                if (ticket == null) throw new Exception("Reserva no encontrada para generar ticket.");

                var fileName = $"ticket_{ticket.ReservationCode}.pdf";
                var path = Path.Combine(Directory.GetCurrentDirectory(), fileName);

                Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Size(PageSizes.A4);
                        page.Margin(2, Unit.Centimetre);
                        page.Header().Text("SKYTRAVEL - TICKET DE VUELO").SemiBold().FontSize(20);
                        page.Content().Column(col =>
                        {
                            col.Item().Text($"Pasajero: {ticket.Passenger.FullName}");
                            col.Item().Text($"Documento: {ticket.Passenger.DocumentNumber}");
                            col.Item().Text($"Vuelo: {ticket.Flight.Code}");
                            col.Item().Text($"Origen: {ticket.Flight.Origin}");
                            col.Item().Text($"Destino: {ticket.Flight.Destination}");
                            col.Item().Text($"Fecha de salida: {ticket.Flight.Departure:yyyy-MM-dd HH:mm}");
                            col.Item().Text($"Asiento: {ticket.AssignedSeat}");
                            col.Item().Text($"Código de reserva: {ticket.ReservationCode}");
                        });
                        page.Footer().AlignCenter().Text("Estado del ticket: Generado");
                    });
                }).GeneratePdf(path);

                // This is for registering the history
                var hist = new TicketHistory
                {
                    ReservationId = ticket.Id,
                    GeneratedAt = DateTime.UtcNow,
                    Status = "Generado",
                    ErrorMessage = null
                };
                _db.TicketHistories.Add(hist);
                _db.SaveChanges();
            }
            catch (Exception ex)
            {
                var hist = new TicketHistory
                {
                    ReservationId = reservation.Id,
                    GeneratedAt = DateTime.UtcNow,
                    Status = "Error",
                    ErrorMessage = ex.Message
                };
                _db.TicketHistories.Add(hist);
                _db.SaveChanges();
                throw;
            }
        }
    }
}
