using Movie_Ticket_Booking_System.Classes.ParentClasses;
using Movie_Ticket_Booking_System.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Movie_Ticket_Booking_System.Classes.ChildClasses
{
    internal class StandardTicket : Ticket, IPrintable
    {
        public string SeatNumber { get; set; }
        public StandardTicket(string seatNumber, string movieName, decimal price) : base(movieName, price)
        {
            SeatNumber = seatNumber;
        }
        public override void PrintTicket()
        {
            base.PrintTicket();
            //Console.WriteLine($"Seat Number\t: {SeatNumber}");
            Console.WriteLine($" | Seat: {SeatNumber}");
        }
        public override string ToString() =>
                 $"{base.ToString()} | Seat: {SeatNumber} | Booked: {(IsBooked ? "Yes" : "No")}";

        public override void PrintInfo()
        {
            //base.PrintInfo();
            Console.WriteLine($"[Ticket #{TicketId}] {MovieName} | Standard | Seat: {SeatNumber} | Price: {Price}  | After Tax: {PriceAfterTax} |  Booked: {(IsBooked ? "Yes" : "No")}");
        }
    }
}
