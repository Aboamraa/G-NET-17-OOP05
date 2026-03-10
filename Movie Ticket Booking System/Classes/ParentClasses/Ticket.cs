using Movie_Ticket_Booking_System.Enums;
using Movie_Ticket_Booking_System.Interfaces;
using Movie_Ticket_Booking_System.Structs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Movie_Ticket_Booking_System.Classes.ParentClasses
{
    internal class Ticket : IPrintable, ICloneable
    {
        public static int TicketCounter = 0;

        private string _movieName;
        private decimal _price;
        public int TicketId { get; private set; }
        public bool IsBooked { get; set; } = false;
        public string MovieName
        {
            get
            {
                return _movieName;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    return;
                }
                _movieName = value;
            }
        }
        //public TicketType Type { get; set; }
        //public SeatLocation Seat { get; set; }
        public decimal Price
        {
            get => _price;
            //set
            //{
            //    if (value > 0)
            //        _price = value;
            //}

        }
        public void SetPrice(decimal price)
        {
            if (price > 0)
                _price = price;
        }
        public void SetPrice(decimal basePrice, decimal multiplier)
        {
            if (basePrice > 0 && multiplier > 0)
                _price = basePrice * multiplier;
        }
        public decimal PriceAfterTax => Math.Round((_price * (decimal)0.14) + _price, 2);
        public decimal? Discount { get; set; }

        public Ticket(string movieName, decimal price)
        {
            TicketId = ++TicketCounter;
            MovieName = movieName;
            SetPrice(price);
        }

        public decimal CalcTotal(decimal taxPercent) => Price + Price * taxPercent / 100;

        public decimal ApplyDiscount()
        {
            if (Discount > 0 || Discount <= Price)
            {
                //Price -= Discount ?? 0;
                SetPrice(Price - (Discount ?? 0));
                Discount = 0;
                return Price;
            }
            return Price;
        }
        public virtual void PrintTicket()
        {
            //Console.WriteLine(
            //    $"Ticket ID\t: {TicketId}\n" +
            //    $"Movie\t: {MovieName}\n" +
            //    //$"\nType\t: {Type}" +
            //    //$"\nSeat\t: {Seat.Row}{Seat.Number}" +
            //    $"\nPrice\t: {Price} \n" +
            //    $"\nPrice After Tax\t: {CalcTotal(14)}"
            //    );
            Console.Write($"Ticket #{TicketId} | {MovieName} | Price: {Price} EGP | After Tax: {PriceAfterTax} EGP");
        }

        public static int getTotalTicketsSold() => TicketCounter;

        public override string ToString() => $"Ticket #{TicketId} | {MovieName} | Price: {Price} EGP | After Tax: {PriceAfterTax} EGP";


        public virtual void PrintInfo() => Console.Write($"Ticket #{TicketId} | {MovieName} | Price: {Price} EGP | After Tax: {PriceAfterTax} EGP | Booked: {(IsBooked ? "Yes" : "No")}");

        public virtual object Clone()
        {
            return new Ticket(this.MovieName, this.Price)
            {
                IsBooked = this.IsBooked,
                Discount = this.Discount
                
            };
        }
    }
}

