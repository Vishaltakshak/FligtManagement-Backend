using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinalProjectFlightManagement.Modules.Model
{
    public enum UserRoles { Admin, Customer, Staff }
    public class User
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int UserId { get; set; }
        [Required]
        public string UserName { get; set; }
        [Required]
        public string UserEmail { get; set; }
        public UserRoles UserRole { get; set; } = UserRoles.Customer;
        [Required]
        public string PasswordHash { get; set; }
        public ICollection<Booking> Bookings{get; set;} = new List<Booking>();
        public DateTime CreatedAt{get; set;} = DateTime.UtcNow;
        public string? RefreshToken{get; set;}
        public DateTime? RefreshTokenExpiry{get; set;}

    }
}