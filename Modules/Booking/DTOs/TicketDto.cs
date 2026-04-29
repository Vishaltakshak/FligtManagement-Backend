namespace FinalProjectFlightManagement.Modules.Booking.Dtos{
    public class TicketDto{
        public int TicketId{get; set;}
        public string TicketNumber{get; set;} = string.Empty;
        public decimal Fare{get; set;}
        public int PassengerId{get; set;}
        public string PassengerFullName{get; set;} = string.Empty;
        public int SeatId{get; set;}
        public string SeatNumber{get; set;} = string.Empty;
        public string SeatClass{get; set;} = string.Empty;



    }
}
// response DTO for ticket (get/api/ticket/{id})