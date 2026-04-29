using FinalProjectFlightManagement.Modules.Model;
using System.ComponentModel.DataAnnotations;
namespace FinalProjectFlightManagement.Modules.User.Dtos{
    public class UpdateProfileDto{
        [Required]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Username must be between 2 and 100 characters.")]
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
        
    }
}