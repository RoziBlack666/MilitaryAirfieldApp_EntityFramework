namespace MilitaryAirfieldApp.Models
{
    public class Flight
    {
        public int FlightID { get; set; }
        public string FlightNumber { get; set; } = "";
        public int AircraftID { get; set; }
        public DateTime FlightDate { get; set; }
        public int PilotID { get; set; }
        public decimal FlightTime { get; set; }

        public virtual Aircraft Aircraft { get; set; } = null!;
        public virtual Pilot Pilot { get; set; } = null!;
    }
}
