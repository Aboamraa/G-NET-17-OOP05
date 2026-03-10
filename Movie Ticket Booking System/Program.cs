using Movie_Ticket_Booking_System.Classes.ChildClasses;
using Movie_Ticket_Booking_System.Classes.ParentClasses;

namespace Movie_Ticket_Booking_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Cinema cinema = new Cinema() { CinemaName = "CineMax" };

            StandardTicket standardTicket = new StandardTicket("A5", "Inception", 100);
            VIPTicket vipTicket = new VIPTicket("Avengers", 200, true);
            IMAXTicket imaxTicket = new IMAXTicket("Dune", 150, true);

            cinema.AddTicket(standardTicket);
            cinema.AddTicket(vipTicket);
            cinema.AddTicket(imaxTicket);

            cinema.OpenCinema();

            cinema.PrintAllTickets();


            Console.WriteLine("\n--- Clone Test ---");
            VIPTicket clonedVipTicket = (VIPTicket)vipTicket.Clone();
            clonedVipTicket.MovieName = "Interstellar";
            clonedVipTicket.IsBooked = false;
            
            Console.Write("Original : ");
            vipTicket.PrintInfo();

            Console.Write("Clone : ");
            clonedVipTicket.PrintInfo();


            Console.WriteLine("\n--- After Cancellation ---");
            cinema.CancelBooking(standardTicket.TicketId);
            standardTicket.PrintInfo();

            Console.WriteLine("\n--- BookingHelper.PrintAll ---");
            BookingHelper.PrintTickets(cinema.Tickets);

            cinema.CloseCinema();
        }
    }
}
