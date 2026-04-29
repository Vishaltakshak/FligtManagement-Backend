namespace FinalProjectFlightManagement.Modules.Airline.Dtos{
    public class AirlineDto{
        public int AirlineId{get; set;}
        public string AirlineName{get; set;} = string.Empty;
        public string AirlineIataCode{get; set;} = string.Empty;
        public int TotalFlights{get; set;}
    }
}