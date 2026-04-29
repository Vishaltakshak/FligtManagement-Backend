using System.ComponentModel.DataAnnotations;
namespace FinalProjectFlightManagement.Modules.Auth.Dtos{
    public class RefreshTokenRequestDto{
        [Required]
        public string AccessToken{get; set;}= string.Empty;
        [Required]
        public string RefreshToken{get; set;}= string.Empty;
    }
}