
using GoTogetherApp.Data;
using GoTogetherApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace GoTogetherApp.Controllers
{
    public class BookingsController : Controller
    {
        private readonly DbHelper _db;

        public BookingsController(DbHelper db)
        {
            _db = db;
        }

        private int? CurrentUserId => HttpContext.Session.GetInt32("UserID");

        // READ: Passenger's reserved seats
        public IActionResult MyBookings()
        {
            if (CurrentUserId == null)
            {
                TempData["Error"] = "Please log in to view your bookings.";
                return RedirectToAction("Login", "Account");
            }

            var bookings = new List<Booking>();
            using var conn = _db.GetConnection();
            conn.Open();

            string sql = @"SELECT b.BookingID, b.RideID, b.PassengerID, b.BookingDate,
                                  r.Route, r.DepartureTime, r.VehicleInfo, u.FullName
                           FROM Bookings b
                           INNER JOIN Rides r ON b.RideID = r.RideID
                           INNER JOIN Users u ON b.PassengerID = u.UserID
                           WHERE b.PassengerID = @PassengerID
                           ORDER BY b.BookingDate DESC";

            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@PassengerID", CurrentUserId.Value);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                bookings.Add(new Booking
                {
                    BookingID = reader.GetInt32(0),
                    RideID = reader.GetInt32(1),
                    PassengerID = reader.GetInt32(2),
                    BookingDate = reader.GetDateTime(3),
                    Route = reader.GetString(4),
                    DepartureTime = reader.GetDateTime(5),
                    VehicleInfo = reader.GetString(6),
                    PassengerName = reader.GetString(7)
                });
            }

            return View(bookings);
        }

        // CREATE BOOKING & DECREMENT SEAT BY 1 (prevents booking when seats == 0)
        [HttpPost]
        public IActionResult Book(int rideId)
        {
            if (CurrentUserId == null)
            {
                TempData["Error"] = "Please log in before booking a seat.";
                return RedirectToAction("Login", "Account");
            }

            using var conn = _db.GetConnection();
            conn.Open();
            using var tx = conn.BeginTransaction();

            try
            {
                // Decrement AvailableSeats only if Active and > 0
                string decrementSql = @"UPDATE Rides
                                      SET AvailableSeats = AvailableSeats - 1
                                      WHERE RideID = @RideID AND Status = 'Active' AND AvailableSeats > 0";

                using (var decCmd = new SqlCommand(decrementSql, conn, tx))
                {
                    decCmd.Parameters.AddWithValue("@RideID", rideId);
                    int updated = decCmd.ExecuteNonQuery();
                    if (updated == 0)
                    {
                        tx.Rollback();
                        TempData["Error"] = "Sorry, no available seats left on this ride.";
                        return RedirectToAction("Index", "Rides");
                    }
                }

                string insertBookingSql = @"INSERT INTO Bookings (RideID, PassengerID, BookingDate)
                                          VALUES (@RideID, @PassengerID, GETDATE())";

                using (var insCmd = new SqlCommand(insertBookingSql, conn, tx))
                {
                    insCmd.Parameters.AddWithValue("@RideID", rideId);
                    insCmd.Parameters.AddWithValue("@PassengerID", CurrentUserId.Value);
                    insCmd.ExecuteNonQuery();
                }

                tx.Commit();
                TempData["Success"] = "Seat booked! Available seats decreased by 1.";
            }
            catch (Exception ex)
            {
                tx.Rollback();
                TempData["Error"] = "Could not complete booking: " + ex.Message;
            }

            return RedirectToAction("MyBookings");
        }

        // CANCEL / DELETE BOOKING & RESTORE SEAT BY 1
        [HttpPost]
        public IActionResult Cancel(int bookingId)
        {
            if (CurrentUserId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            using var conn = _db.GetConnection();
            conn.Open();
            using var tx = conn.BeginTransaction();

            try
            {
                int rideId = 0;
                string getRideSql = @"SELECT RideID FROM Bookings
                                    WHERE BookingID = @BookingID AND PassengerID = @PassengerID";

                using (var getCmd = new SqlCommand(getRideSql, conn, tx))
                {
                    getCmd.Parameters.AddWithValue("@BookingID", bookingId);
                    getCmd.Parameters.AddWithValue("@PassengerID", CurrentUserId.Value);
                    var obj = getCmd.ExecuteScalar();
                    if (obj == null)
                    {
                        tx.Rollback();
                        TempData["Error"] = "Booking not found.";
                        return RedirectToAction("MyBookings");
                    }
                    rideId = (int)obj;
                }

                string delSql = "DELETE FROM Bookings WHERE BookingID = @BookingID";
                using (var delCmd = new SqlCommand(delSql, conn, tx))
                {
                    delCmd.Parameters.AddWithValue("@BookingID", bookingId);
                    delCmd.ExecuteNonQuery();
                }

                string restoreSql = "UPDATE Rides SET AvailableSeats = AvailableSeats + 1 WHERE RideID = @RideID";
                using (var resCmd = new SqlCommand(restoreSql, conn, tx))
                {
                    resCmd.Parameters.AddWithValue("@RideID", rideId);
                    resCmd.ExecuteNonQuery();
                }

                tx.Commit();
                TempData["Success"] = "Booking cancelled and seat restored.";
            }
            catch (Exception ex)
            {
                tx.Rollback();
                TempData["Error"] = "Error cancelling booking: " + ex.Message;
            }

            return RedirectToAction("MyBookings");
        }
    }
}