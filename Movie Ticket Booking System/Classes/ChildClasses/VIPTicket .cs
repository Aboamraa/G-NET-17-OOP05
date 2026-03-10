using Movie_Ticket_Booking_System.Classes.ParentClasses;
using Movie_Ticket_Booking_System.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Movie_Ticket_Booking_System.Classes.ChildClasses
{
    internal class VIPTicket : Ticket, IPrintable, ICloneable
    {
        public bool LoungeAccess { get; set; }
        public decimal ServiceFee { get; set; } = 50;

        public VIPTicket(string movieName, decimal price, bool loungeAccess) : base(movieName, price)
        {
            LoungeAccess = loungeAccess;
        }
        public override void PrintTicket()
        {
            base.PrintTicket();
            //Console.WriteLine(
            //    $"Lounge Access\t: {(LoungeAccess ? "Yes" : "No")}" +
            //    $"\nService Fee\t: {ServiceFee} EGP"
            //    );
            Console.WriteLine($" | Lounge {(LoungeAccess ? "Yes" : "No")} | Service Fee: {ServiceFee} EGP");
        }
        public override string ToString() =>
            $"{base.ToString()} | Lounge {(LoungeAccess ? "Yes" : "No")} | Service Fee: {ServiceFee} EGP";

        public override void PrintInfo()
        {
            //base.PrintInfo();
            Console.WriteLine($"[Ticket #{TicketId}] {MovieName} | VIP | Lounge {(LoungeAccess ? "Yes" : "No")} | Fee: {ServiceFee} | Price: {Price} | After Tax: {PriceAfterTax} | Booked: {(IsBooked ? "Yes" : "No")}");
        }

        public override object Clone()
        {
            return new VIPTicket(this.MovieName, this.Price, this.LoungeAccess)
            {
                Discount = this.Discount,
                IsBooked = this.IsBooked
            };
        }
    }
}
