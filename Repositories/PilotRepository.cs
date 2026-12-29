using Microsoft.EntityFrameworkCore;
using MilitaryAirfieldApp.Data;
using MilitaryAirfieldApp.Models;
using System.Data;

namespace MilitaryAirfieldApp.Repositories
{
    public class PilotRepository
    {
        private readonly MilitaryAirfieldContext _context;

        public PilotRepository(MilitaryAirfieldContext context)
        {
            _context = context;
        }

        public List<Pilot> GetAll() => _context.Pilots
            .AsNoTracking()
            .OrderBy(p => p.FullName)
            .ToList();

        public void Add(Pilot pilot)
        {
            _context.Pilots.Add(pilot);
            _context.SaveChanges();
        }

        public void Update(Pilot pilot)
        {
            var existing = _context.Pilots.Find(pilot.PilotID);
            if (existing == null)
                throw new InvalidOperationException("Пилот не найден");

            existing.FullName = pilot.FullName;
            existing.RankName = pilot.RankName;
            existing.Address = pilot.Address;
            existing.Phone = pilot.Phone;
            existing.Education = pilot.Education;

            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var pilot = _context.Pilots.Find(id);
            if (pilot != null)
            {
                _context.Pilots.Remove(pilot);
                _context.SaveChanges();
            }
        }

        public List<Pilot> GetPilotsByFullName(string text) => _context.Pilots.AsNoTracking()
            .Where(p => EF.Functions.Like(p.FullName, $"%{text.Trim()}%"))
            .ToList();

        public List<Pilot> GetPilotsByRankAndFullName(string name, string rank) => _context.Pilots.AsNoTracking()
            .Where(p => EF.Functions.Like(p.FullName, $"%{name.Trim()}%")
                        && EF.Functions.Like(p.RankName, $"%{rank.Trim()}%"))
            .ToList();

        public List<Pilot> GetPilotsByRank(string rank) => _context.Pilots.AsNoTracking()
            .Where(p => EF.Functions.Like(p.RankName, $"%{rank.Trim()}%"))
            .OrderBy(p => p.FullName)
            .ToList();

        public List<Pilot> GetPilotsByFlightDate(DateTime date) => _context.Flights.AsNoTracking()
            .Where(f => f.FlightDate == date.Date)
            .Select(f => f.Pilot)
            .Distinct()
            .ToList();

        public DataTable GetMonthlyPilotFlights()
        {
            var rows = _context.Flights.AsNoTracking()
                .GroupBy(f => new
                {
                    f.Pilot.FullName,
                    f.FlightDate.Year,
                    f.FlightDate.Month
                })
                .Select(g => new
                {
                    g.Key.FullName,
                    FlightYear = g.Key.Year,
                    FlightMonth = g.Key.Month,
                    FlightsCount = g.Count()
                })
                .OrderBy(r => r.FlightYear).ThenBy(r => r.FlightMonth)
                .ThenBy(r => r.FullName)
                .ToList();

            var table = new DataTable();
            table.Columns.Add("FullName", typeof(string));
            table.Columns.Add("FlightYear", typeof(int));
            table.Columns.Add("FlightMonth", typeof(int));
            table.Columns.Add("FlightsCount", typeof(int));

            foreach (var r in rows)
                table.Rows.Add(r.FullName, r.FlightYear, r.FlightMonth, r.FlightsCount);

            return table;
        }
    }
}