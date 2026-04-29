namespace FinalProjectFlightManagement.Modules.User.Dtos{
    public class UserProfileDto{
        public int UserId{get; set;}
        public string UserName{get; set;} = string.Empty;
        public string UserEmail{get; set;} = string.Empty;
        public string Role{get; set;} = string.Empty;
        public DateTime CreatedAt{get; set;}
        public int TotalBookings{get; set;}
    }
}
// response DTO for user profile (Get/api/user/profile)