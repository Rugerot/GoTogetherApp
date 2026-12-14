namespace GoTogetherApp.Models
{
    public class Booking
    {
        public int BookingID { get; set; }
        public int RideID { get; set; }
        public int PassengerID { get; set; }
        public DateTime BookingDate { get; set; }

        // Display fields joined from Rides and Users
        public string PassengerName { get; set; } = string.Empty;
        public string Route { get; set; } = string.Empty;
        public DateTime DepartureTime { get; set; }
        public string VehicleInfo { get; set; } = string.Empty;
    }
}