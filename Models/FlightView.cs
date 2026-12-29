namespace MilitaryAirfieldApp.Models
{
    public class FlightView
    {
        public int FlightID { get; set; }
        public string FlightNumber { get; set; } = "";
        public string PilotName { get; set; } = "";
        public string AircraftNumber { get; set; } = "";
        public DateTime FlightDate { get; set; }
        public decimal FlightTime { get; set; }
    }
}
