namespace FinalProjectFlightManagement.Modules.Airport.Dtos{
    public class AirportDto{
        public int AirportId{get; set;}
        public string AirportName{get; set;} = string.Empty;
        public string City{get; set;} = string.Empty;
        public string IataCode{get; set;} = string.Empty;
    }
}