using System.ComponentModel.DataAnnotations;

namespace GoTogetherApp.Models
{
    public class Ride
    {
        public int RideID { get; set; }

        [Required(ErrorMessage = "Driver is required.")]
        public int DriverID { get; set; }

        public string DriverName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Departure route is required.")]
        [StringLength(150)]
        public string Route { get; set; } = string.Empty;

        [Required(ErrorMessage = "Departure time is required.")]
        public DateTime DepartureTime { get; set; } = DateTime.Now.AddHours(1);

        [Required(ErrorMessage = "Vehicle model and plate number are required.")]
        [StringLength(100)]
        public string VehicleInfo { get; set; } = string.Empty;

        [Range(1, 20, ErrorMessage = "Available seats must be at least 1.")]
        public int AvailableSeats { get; set; } = 1;

        public string Status { get; set; } = "Active";
    }
}