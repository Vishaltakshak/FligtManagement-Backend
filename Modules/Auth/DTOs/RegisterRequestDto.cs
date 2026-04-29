using System.ComponentModel.DataAnnotations;
using FinalProjectFlightManagement.Modules.Model;
namespace FinalProjectFlightManagement.Modules.Auth.DTOs{
    public class RegisterRequestDto{
        [Required]
        public string UserName{get; set;} = string.Empty;
        [Required]
        [EmailAddress]
        public string Email{get; set;}= string.Empty;
        [Required]
        [MinLength(8, ErrorMessage = "Password must be at least 8 characters long")]
        public string Password{get; set;}= string.Empty;
        [Required]
        [Compare("Password",ErrorMessage = "Password and Confirm Password must match")]
        public string ConfirmPassword{get; set;}= string.Empty;
        [Required]
        public UserRoles Role{get; set;} = UserRoles.Customer;
    }
}