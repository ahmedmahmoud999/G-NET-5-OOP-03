namespace ConsoleApp6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using System;

public abstract class Ticket
        {
            private static int ticketCounter = 0;
            private int ticketId;
            private string movieName;
            private decimal price;

            public int TicketId
            {
                get { return ticketId; }
                private set { ticketId = value; }
            }

            public string MovieName
            {
                get { return movieName; }
                set
                {
                    if (!string.IsNullOrEmpty(value))
                        movieName = value;
                }
            }

            public decimal Price
            {
                get { return price; }
                set
                {
                    if (value > 0)
                        price = value;
                }
            }

            public decimal PriceAfterTax
            {
                get { return Price * 1.14m; }
            }

            public Ticket(string movieName, decimal price)
            {
                ticketCounter++;
                TicketId = ticketCounter;
                MovieName = movieName;
                Price = price;
            }

            public static int GetTotalTickets()
            {
                return ticketCounter;
            }

            public override string ToString()
            {
                return $"Ticket ID: {TicketId}, Movie: {MovieName}, Price: {Price:C2}, Price After Tax: {PriceAfterTax:C2}";
            }
        }

        public class StandardTicket : Ticket
        {
            private string seatNumber;

            public string SeatNumber
            {
                get { return seatNumber; }
                set { seatNumber = value; }
            }

            public StandardTicket(string movieName, decimal price, string seatNumber) : base(movieName, price)
            {
                SeatNumber = seatNumber;
            }

            public override string ToString()
            {
                return base.ToString() + $", Seat: {SeatNumber}, Type: Standard";
            }
        }

        public class VIPTicket : Ticket
        {
            private bool loungeAccess;
            private decimal serviceFee;

            public bool LoungeAccess
            {
                get { return loungeAccess; }
                set { loungeAccess = value; }
            }

            public decimal ServiceFee
            {
                get { return serviceFee; }
                set { serviceFee = value; }
            }

            public VIPTicket(string movieName, decimal price, bool loungeAccess) : base(movieName, price)
            {
                LoungeAccess = loungeAccess;
                ServiceFee = 50;
            }

            public override string ToString()
            {
                return base.ToString() + $", Lounge Access: {LoungeAccess}, Service Fee: {ServiceFee:C2}, Type: VIP";
            }
        }

        public class IMAXTicket : Ticket
        {
            private bool is3D;

            public bool Is3D
            {
                get { return is3D; }
                set { is3D = value; }
            }

            public IMAXTicket(string movieName, decimal price, bool is3D) : base(movieName, price)
            {
                Is3D = is3D;
                if (is3D)
                    Price += 30;
            }

            public override string ToString()
            {
                return base.ToString() + $", 3D: {Is3D}, Type: IMAX";
            }
        }

        public class Projector
        {
            private bool isOn;

            public Projector()
            {
                isOn = false;
            }

            public void TurnOn()
            {
                isOn = true;
                Console.WriteLine("Projector is now ON.");
            }

            public void TurnOff()
            {
                isOn = false;
                Console.WriteLine("Projector is now OFF.");
            }

            public bool IsOn()
            {
                return isOn;
            }
        }

        public class Cinema
        {
            private string cinemaName;
            private Projector projector;
            private Ticket[] tickets;
            private int ticketCount;

            public string CinemaName
            {
                get { return cinemaName; }
                set
                {
                    if (!string.IsNullOrEmpty(value))
                        cinemaName = value;
                }
            }

            public Cinema(string cinemaName)
            {
                CinemaName = cinemaName;
                projector = new Projector();
                tickets = new Ticket[20];
                ticketCount = 0;
            }

            public bool AddTicket(Ticket t)
            {
                if (ticketCount < tickets.Length)
                {
                    tickets[ticketCount] = t;
                    ticketCount++;
                    return true;
                }
                return false;
            }

            public void PrintAllTickets()
            {
                Console.WriteLine($"Cinema: {CinemaName}");
                for (int i = 0; i < ticketCount; i++)
                {
                    if (tickets[i] != null)
                    {
                        Console.WriteLine(tickets[i].ToString());
                    }
                }
            }

            public void OpenCinema()
            {
                Console.WriteLine($"Opening {CinemaName}...");
                projector.TurnOn();
            }

            public void CloseCinema()
            {
                Console.WriteLine($"Closing {CinemaName}...");
                projector.TurnOff();
            }
        }

        class Program
        {
            static void Main()
            {
                Cinema cinema = new Cinema("Grand Cinema");
                cinema.OpenCinema();

                StandardTicket standard = new StandardTicket("The Dark Knight", 80, "A12");
                VIPTicket vip = new VIPTicket("Inception", 120, true);
                IMAXTicket imax = new IMAXTicket("Avatar", 150, true);

                cinema.AddTicket(standard);
                cinema.AddTicket(vip);
                cinema.AddTicket(imax);

                Console.WriteLine("\n--- All Tickets ---");
                cinema.PrintAllTickets();
                Console.WriteLine($"\nTotal tickets created: {Ticket.GetTotalTickets()}");

                cinema.CloseCinema();
            }
        }
    }
    }
}
