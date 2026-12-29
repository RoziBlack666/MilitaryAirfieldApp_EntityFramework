using Microsoft.EntityFrameworkCore;
using MilitaryAirfieldApp.Data;
using MilitaryAirfieldApp.Models;
using System.Data;

namespace MilitaryAirfieldApp.Repositories
{
    public class FlightRepository
    {
        private readonly MilitaryAirfieldContext _context;

        public FlightRepository(MilitaryAirfieldContext context) => _context = context;

        public List<Flight> GetAll() => _context.Flights.AsNoTracking()
            .OrderByDescending(f => f.FlightTime)
            .ThenByDescending(f => f.FlightID)
            .ToList();

        public List<FlightView> GetAllForDisplay() => _context.Flights.AsNoTracking()
            .OrderByDescending(f => f.FlightDate)
            .ThenByDescending(f => f.FlightID)
            .Select(f => new FlightView
            {
                FlightID = f.FlightID,
                FlightNumber = f.FlightNumber,
                PilotName = f.Pilot.FullName,
                AircraftNumber = f.Aircraft.AircraftNumber,
                FlightDate = f.FlightDate,
                FlightTime = f.FlightTime
            })
            .ToList();

        public void Add(Flight f) 
        { 
            _context.Flights.Add(f); 
            _context.SaveChanges(); 
        }
        public void Update(Flight f) 
        {
            var existing = _context.Flights.Find(f.FlightID);
            if (existing == null)
                throw new InvalidOperationException("Полёт не найден");

            existing.FlightNumber = f.FlightNumber;
            existing.AircraftID = f.AircraftID;
            existing.FlightDate = f.FlightDate;
            existing.PilotID = f.PilotID;
            existing.FlightTime = f.FlightTime;

            _context.SaveChanges();
        }
        public void Delete(int id)
        {
            var f = _context.Flights.Find(id);
            if (f != null) { _context.Flights.Remove(f); _context.SaveChanges(); }
        }

        public Flight? GetById(int id) => _context.Flights.Find(id);

        public List<FlightView> GetFlightsByDate(DateTime? date) => _context.Flights.AsNoTracking()
            .Where(f => date == null || f.FlightDate == date.Value.Date)
            .Select(f => new FlightView
            {
                FlightID = f.FlightID,
                FlightNumber = f.FlightNumber,
                PilotName = f.Pilot.FullName,
                AircraftNumber = f.Aircraft.AircraftNumber,
                FlightDate = f.FlightDate,
                FlightTime = f.FlightTime
            })
            .ToList();

        public List<FlightView> GetFlightsByDateForReport(DateTime date) => GetFlightsByDate(date);

        public DataTable GetPilotFlightCounts()
        {
            var rows = _context.Pilots.AsNoTracking()
                .Select(p => new
                {
                    p.PilotID,
                    p.FullName,
                    FlightCount = p.Flights.Count
                })
                .OrderBy(r => r.FullName)
                .ToList();

            var table = new DataTable();
            table.Columns.Add("PilotID", typeof(int));
            table.Columns.Add("FullName", typeof(string));
            table.Columns.Add("FlightCount", typeof(int));

            foreach (var r in rows)
                table.Rows.Add(r.PilotID, r.FullName, r.FlightCount);

            return table;
        }
    }
}
