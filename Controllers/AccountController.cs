
using GoTogetherApp.Data;
using GoTogetherApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace GoTogetherApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly DbHelper _db;

        public AccountController(DbHelper db)
        {
            _db = db;
        }

        [HttpGet]
        public IActionResult Register()
        {
            HttpContext.Session.Clear();
            return View(new User());
        }

        


        [HttpPost]
        public IActionResult Register(User user)
        {
            if (!ModelState.IsValid)
            {
                return View(user);
            }

            try
            {
                using var conn = _db.GetConnection();
                conn.Open();

                string checkSql = "SELECT COUNT(*) FROM Users WHERE EmployeeCode = @EmployeeCode";
                using (var checkCmd = new SqlCommand(checkSql, conn))
                {
                    checkCmd.Parameters.AddWithValue("@EmployeeCode", user.EmployeeCode.Trim());
                    int exists = (int)checkCmd.ExecuteScalar();
                    if (exists > 0)
                    {
                        ModelState.AddModelError("EmployeeCode", "That Employee ID / work email is already registered.");
                        return View(user);
                    }
                }

                string insertSql = @"INSERT INTO Users (FullName, EmployeeCode, Phone, Password)
                                   VALUES (@FullName, @EmployeeCode, @Phone, @Password)";
                using var cmd = new SqlCommand(insertSql, conn);
                cmd.Parameters.AddWithValue("@FullName", user.FullName.Trim());
                cmd.Parameters.AddWithValue("@EmployeeCode", user.EmployeeCode.Trim());
                cmd.Parameters.AddWithValue("@Phone", user.Phone.Trim());
                cmd.Parameters.AddWithValue("@Password", user.Password);
                cmd.ExecuteNonQuery();

                TempData["Success"] = "Registration successful! Please log in.";
                return RedirectToAction("Login");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Could not register account: " + ex.Message;
                return View(user);
            }
        }

        [HttpGet]
        public IActionResult Login()
        {
            if (HttpContext.Session.GetInt32("UserID") != null)
            {
                return RedirectToAction("Index", "Rides");
            }

            return View(new LoginViewModel());
        }

        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                using var conn = _db.GetConnection();
                conn.Open();

                string sql = @"SELECT UserID, FullName FROM Users
                               WHERE EmployeeCode = @EmployeeCode AND Password = @Password";
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@EmployeeCode", model.EmployeeCode.Trim());
                cmd.Parameters.AddWithValue("@Password", model.Password);

                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    HttpContext.Session.Clear();
                    HttpContext.Session.SetInt32("UserID", reader.GetInt32(0));
                    HttpContext.Session.SetString("FullName", reader.GetString(1));
                    HttpContext.Session.SetInt32("UserID", reader.GetInt32(0));
                    HttpContext.Session.SetString("FullName", reader.GetString(1));
                    TempData["Success"] = "Welcome back, " + reader.GetString(1) + "!";
                    return RedirectToAction("Index", "Rides");
                }

                TempData["Error"] = "Invalid Employee ID/work email or password.";
                return View(model);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Login error: " + ex.Message;
                return View(model);
            }
        }

        [HttpPost]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            TempData["Success"] = "You have been logged out.";
            return RedirectToAction("Login");
        }
    }
}