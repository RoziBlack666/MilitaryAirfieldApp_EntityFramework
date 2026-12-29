using Microsoft.EntityFrameworkCore;
using MilitaryAirfieldApp.Data;
using MilitaryAirfieldApp.Models;
using System.Data;

namespace MilitaryAirfieldApp.Repositories
{
    public class AircraftRepository
    {
        private readonly MilitaryAirfieldContext _context;

        public AircraftRepository(MilitaryAirfieldContext context) => _context = context;

        public List<Aircraft> GetAll() => _context.Aircraft
            .AsNoTracking()
            .OrderBy(a => a.AircraftID)
            .ToList();
        public List<Aircraft> GetAllOrderByNumber() => _context.Aircraft.AsNoTracking().OrderBy(a => a.AircraftNumber).ToList();
        public List<Aircraft> GetAllOrderByModel() => _context.Aircraft.AsNoTracking().OrderBy(a => a.AircraftModel).ToList();
        public List<Aircraft> GetAllOrderByTakeOffWeight() => _context.Aircraft.AsNoTracking().OrderBy(a => a.TakeoffWeight).ToList();
        public List<Aircraft> GetAllOrderByMsxSpeed() => _context.Aircraft.AsNoTracking().OrderBy(a => a.MaxSpeed).ToList();

        public void Add(Aircraft a) 
        { 
            _context.Aircraft.Add(a); 
            _context.SaveChanges(); 
        }
        public void Update(Aircraft a) 
        { 
            var existing = _context.Aircraft.Find(a.AircraftID);
            if (existing == null)
                throw new InvalidOperationException("Самолёт не найден");

            existing.AircraftNumber = a.AircraftNumber;
            existing.AircraftModel = a.AircraftModel;
            existing.TakeoffWeight = a.TakeoffWeight;
            existing.MaxSpeed = a.MaxSpeed;
                       
            _context.SaveChanges();
        }
        public void Delete(int id)
        {
            var a = _context.Aircraft.Find(id);
            if (a != null) { _context.Aircraft.Remove(a); _context.SaveChanges(); }
        }

        public List<Aircraft> GetAircraftByModel(string text) => _context.Aircraft.AsNoTracking()
            .Where(a => EF.Functions.Like(a.AircraftModel, $"%{text.Trim()}%"))
            .OrderBy(a => a.AircraftID)
            .ToList();

        public List<Aircraft> GetAircraftByModelOrderByNumber(string text) => _context.Aircraft.AsNoTracking()
            .Where(a => EF.Functions.Like(a.AircraftModel, $"%{text.Trim()}%"))
            .OrderBy(a => a.AircraftNumber)
            .ToList();

        public List<Aircraft> GetAircraftByModelOrderByModel(string text) => _context.Aircraft.AsNoTracking()
            .Where(a => EF.Functions.Like(a.AircraftModel, $"%{text.Trim()}%"))
            .OrderBy(a => a.AircraftModel)
            .ToList();

        public List<Aircraft> GetAircraftByModelOrderByTakeOffWeight(string text) => _context.Aircraft.AsNoTracking()
            .Where(a => EF.Functions.Like(a.AircraftModel, $"%{text.Trim()}%"))
            .OrderBy(a => a.TakeoffWeight)
            .ToList();

        public List<Aircraft> GetAircraftByModelOrderByMaxSpeed(string text) => _context.Aircraft.AsNoTracking()
            .Where(a => EF.Functions.Like(a.AircraftModel, $"%{text.Trim()}%"))
            .OrderBy(a => a.MaxSpeed)
            .ToList();

        public List<Aircraft> GetAircraftByFlightHours(decimal hours) => _context.Aircraft.AsNoTracking()
            .Where(a => a.Flights.Sum(f => f.FlightTime) >= hours)
            .Select(a => new Aircraft
            {
                AircraftNumber = a.AircraftNumber,
                AircraftModel = a.AircraftModel
            })
            .ToList();
    }
}
