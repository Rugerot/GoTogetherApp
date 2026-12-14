using System.ComponentModel.DataAnnotations;

namespace GoTogetherApp.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Employee ID or work email is required.")]
        public string EmployeeCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required.")]
        public string Password { get; set; } = string.Empty;
    }
}