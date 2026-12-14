
using GoTogetherApp.Data;
using GoTogetherApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace GoTogetherApp.Controllers
{
    public class RidesController : Controller
    {
        private readonly DbHelper _db;

        public RidesController(DbHelper db)
        {
            _db = db;
        }

        private int? CurrentUserId => HttpContext.Session.GetInt32("UserID");

        // READ: Active rides with at least 1 available seat
        public IActionResult Index()
        {
            var rides = new List<Ride>();

            try
            {
                using var conn = _db.GetConnection();
                conn.Open();

                string sql = @"SELECT r.RideID, r.DriverID, u.FullName AS DriverName, r.Route,
                                      r.DepartureTime, r.VehicleInfo, r.AvailableSeats, r.Status
                               FROM Rides r
                               INNER JOIN Users u ON r.DriverID = u.UserID
                               WHERE r.Status = 'Active' AND r.AvailableSeats > 0
                               ORDER BY r.DepartureTime ASC";

                using var cmd = new SqlCommand(sql, conn);
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    rides.Add(new Ride
                    {
                        RideID = reader.GetInt32(0),
                        DriverID = reader.GetInt32(1),
                        DriverName = reader.GetString(2),
                        Route = reader.GetString(3),
                        DepartureTime = reader.GetDateTime(4),
                        VehicleInfo = reader.GetString(5),
                        AvailableSeats = reader.GetInt32(6),
                        Status = reader.GetString(7)
                    });
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error loading rides: " + ex.Message;
            }

            return View(rides);
        }

        // READ: Rides offered by the current logged-in driver
        public IActionResult MyRides()
        {
            if (CurrentUserId == null)
            {
                TempData["Error"] = "Please log in to manage your offered rides.";
                return RedirectToAction("Login", "Account");
            }

            var rides = new List<Ride>();
            using var conn = _db.GetConnection();
            conn.Open();

            string sql = @"SELECT RideID, DriverID, Route, DepartureTime, VehicleInfo, AvailableSeats, Status
                           FROM Rides
                           WHERE DriverID = @DriverID
                           ORDER BY DepartureTime DESC";

            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@DriverID", CurrentUserId.Value);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                rides.Add(new Ride
                {
                    RideID = reader.GetInt32(0),
                    DriverID = reader.GetInt32(1),
                    Route = reader.GetString(2),
                    DepartureTime = reader.GetDateTime(3),
                    VehicleInfo = reader.GetString(4),
                    AvailableSeats = reader.GetInt32(5),
                    Status = reader.GetString(6)
                });
            }

            return View(rides);
        }

        // CREATE: Post a ride offer
        [HttpGet]
        public IActionResult Create()
        {
            if (CurrentUserId == null)
            {
                TempData["Error"] = "Please log in first to post a ride offer.";
                return RedirectToAction("Login", "Account");
            }

            return View(new Ride { DepartureTime = DateTime.Now.AddHours(2), AvailableSeats = 3 });
        }

        [HttpPost]
        public IActionResult Create(Ride ride)
        {
            if (CurrentUserId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            ModelState.Remove("DriverName");
            ModelState.Remove("Status");
            ride.DriverID = CurrentUserId.Value;

            if (!ModelState.IsValid)
            {
                return View(ride);
            }

            try
            {
                using var conn = _db.GetConnection();
                conn.Open();

                string sql = @"INSERT INTO Rides (DriverID, Route, DepartureTime, VehicleInfo, AvailableSeats, Status)
                               VALUES (@DriverID, @Route, @DepartureTime, @VehicleInfo, @AvailableSeats, 'Active')";

                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@DriverID", ride.DriverID);
                cmd.Parameters.AddWithValue("@Route", ride.Route.Trim());
                cmd.Parameters.AddWithValue("@DepartureTime", ride.DepartureTime);
                cmd.Parameters.AddWithValue("@VehicleInfo", ride.VehicleInfo.Trim());
                cmd.Parameters.AddWithValue("@AvailableSeats", ride.AvailableSeats);
                cmd.ExecuteNonQuery();

                TempData["Success"] = "Ride offer published!";
                return RedirectToAction("MyRides");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Could not post ride: " + ex.Message;
                return View(ride);
            }
        }

        // UPDATE: Edit an existing ride offer
        [HttpGet]
        public IActionResult Edit(int id)
        {
            if (CurrentUserId == null) return RedirectToAction("Login", "Account");

            using var conn = _db.GetConnection();
            conn.Open();

            string sql = @"SELECT RideID, DriverID, Route, DepartureTime, VehicleInfo, AvailableSeats, Status
                           FROM Rides WHERE RideID = @RideID AND DriverID = @DriverID";

            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@RideID", id);
            cmd.Parameters.AddWithValue("@DriverID", CurrentUserId.Value);

            using var reader = cmd.ExecuteReader();
            if (!reader.Read())
            {
                TempData["Error"] = "Ride not found or you are not the driver.";
                return RedirectToAction("MyRides");
            }

            var ride = new Ride
            {
                RideID = reader.GetInt32(0),
                DriverID = reader.GetInt32(1),
                Route = reader.GetString(2),
                DepartureTime = reader.GetDateTime(3),
                VehicleInfo = reader.GetString(4),
                AvailableSeats = reader.GetInt32(5),
                Status = reader.GetString(6)
            };

            return View(ride);
        }

        [HttpPost]
        public IActionResult Edit(Ride ride)
        {
            if (CurrentUserId == null) return RedirectToAction("Login", "Account");

            ModelState.Remove("DriverName");
            ride.DriverID = CurrentUserId.Value;

            if (ride.AvailableSeats < 0)
            {
                ModelState.AddModelError("AvailableSeats", "Available seats cannot be negative.");
            }

            if (!ModelState.IsValid)
            {
                return View(ride);
            }

            try
            {
                using var conn = _db.GetConnection();
                conn.Open();

                string sql = @"UPDATE Rides
                               SET Route = @Route,
                                   DepartureTime = @DepartureTime,
                                   VehicleInfo = @VehicleInfo,
                                   AvailableSeats = @AvailableSeats,
                                   Status = @Status
                               WHERE RideID = @RideID AND DriverID = @DriverID";

                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Route", ride.Route.Trim());
                cmd.Parameters.AddWithValue("@DepartureTime", ride.DepartureTime);
                cmd.Parameters.AddWithValue("@VehicleInfo", ride.VehicleInfo.Trim());
                cmd.Parameters.AddWithValue("@AvailableSeats", ride.AvailableSeats);
                cmd.Parameters.AddWithValue("@Status", ride.Status);
                cmd.Parameters.AddWithValue("@RideID", ride.RideID);
                cmd.Parameters.AddWithValue("@DriverID", CurrentUserId.Value);
                cmd.ExecuteNonQuery();

                TempData["Success"] = "Ride updated successfully!";
                return RedirectToAction("MyRides");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Could not update ride: " + ex.Message;
                return View(ride);
            }
        }

        // CANCEL RIDE (Updates Status to 'Cancelled')
        [HttpPost]
        public IActionResult Cancel(int id)
        {
            if (CurrentUserId == null) return RedirectToAction("Login", "Account");

            try
            {
                using var conn = _db.GetConnection();
                conn.Open();

                string sql = @"UPDATE Rides SET Status = 'Cancelled'
                               WHERE RideID = @RideID AND DriverID = @DriverID";

                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@RideID", id);
                cmd.Parameters.AddWithValue("@DriverID", CurrentUserId.Value);
                cmd.ExecuteNonQuery();

                TempData["Success"] = "Ride has been cancelled.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error cancelling ride: " + ex.Message;
            }

            return RedirectToAction("MyRides");
        }

        // DELETE RIDE (Removes ride & its bookings cleanly inside a transaction)
        [HttpPost]
        public IActionResult Delete(int id)
        {
            if (CurrentUserId == null) return RedirectToAction("Login", "Account");

            using var conn = _db.GetConnection();
            conn.Open();
            using var tx = conn.BeginTransaction();

            try
            {
                string delBookings = "DELETE FROM Bookings WHERE RideID = @RideID";
                using (var cmd1 = new SqlCommand(delBookings, conn, tx))
                {
                    cmd1.Parameters.AddWithValue("@RideID", id);
                    cmd1.ExecuteNonQuery();
                }

                string delRide = "DELETE FROM Rides WHERE RideID = @RideID AND DriverID = @DriverID";
                using (var cmd2 = new SqlCommand(delRide, conn, tx))
                {
                    cmd2.Parameters.AddWithValue("@RideID", id);
                    cmd2.Parameters.AddWithValue("@DriverID", CurrentUserId.Value);
                    int rows = cmd2.ExecuteNonQuery();
                    if (rows == 0)
                    {
                        tx.Rollback();
                        TempData["Error"] = "Ride could not be deleted.";
                        return RedirectToAction("MyRides");
                    }
                }

                tx.Commit();
                TempData["Success"] = "Ride deleted.";
            }
            catch (Exception ex)
            {
                tx.Rollback();
                TempData["Error"] = "Delete failed: " + ex.Message;
            }

            return RedirectToAction("MyRides");
        }
    }
}