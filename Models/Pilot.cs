namespace MilitaryAirfieldApp.Models
{
    public class Pilot
    {
        public int PilotID { get; set; }
        public string FullName { get; set; } = "";
        public string RankName { get; set; } = "";
        public string Address { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Education { get; set; } = "";

        public virtual ICollection<Flight> Flights { get; set; } = new List<Flight>();        
        public virtual ICollection<Aircraft> Aircrafts { get; set; } = new List<Aircraft>();
    }
}
