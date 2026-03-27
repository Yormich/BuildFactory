using BuildFactory.Models.DatabaseModels;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using System.ComponentModel.DataAnnotations;

namespace BuildFactory.Models.ViewModels
{
    public class AuthenticationViewModel
    {
        //login data
        public string Login {  get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;


        //register data
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*[0-9]).{8,40}$",
    ErrorMessage = "Password must be 8-40 characters long and include at least one uppercase letter, one lowercase letter, and one digit.")]
        public string NewPassword { get; set; } = string.Empty;
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*[0-9]).{8,40}$",
    ErrorMessage = "Password must be 8-40 characters long and include at least one uppercase letter, one lowercase letter, and one digit.")]
        public string RepeatedPassword {  get; set; } = string.Empty; 
        //email, username, user type
        public UserLoginInfo? UserLoginInfo { get; set; }

        //all needed for customer registration information
        public Customer? CustomerInfo { get; set; }
    }
}