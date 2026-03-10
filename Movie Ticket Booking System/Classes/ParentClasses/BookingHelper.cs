using Movie_Ticket_Booking_System.Interfaces;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Movie_Ticket_Booking_System.Classes.ParentClasses
{
    internal static class BookingHelper
    {
        private static int counter = 0;
        public static double CalcGroupDiscount(int numberOfTickets, double pricePerTicket)
        {
            if (numberOfTickets >= 5)
                return numberOfTickets * pricePerTicket * 0.1;
            return numberOfTickets * pricePerTicket;
        }
        public static string GenerateBookingReference()
        {
            return $"BK-{counter}";
        }

        public static void PrintTickets(IPrintable[] tickets)
        {
            foreach (var ticket in tickets)
            {
                if (ticket != null)
                {
                    ticket.PrintInfo();
                    //Console.WriteLine();

                }
            }
        }
    }
}
