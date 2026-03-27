using BuildFactory.Models.DatabaseModels;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace BuildFactory.Models.ViewModels
{
    public class UserViewModel
    {
        public UserLoginInfo? LoginInfo { get; set; }
        public Dictionary<string, (string Controller, string Display)> Actions { get; set; } = new();
        public string ActiveAction { get; set; } = string.Empty;

        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*[0-9]).{8,40}$",
    ErrorMessage = "Password must be 8-40 characters long and include at least one uppercase letter, one lowercase letter, and one digit.")]
        public string? RepeatedPassword { get; set; } = string.Empty;

        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*[0-9]).{8,40}$",
    ErrorMessage = "Password must be 8-40 characters long and include at least one uppercase letter, one lowercase letter, and one digit.")]
        public string? NewPassword { get; set; } = string.Empty;
    }
}
