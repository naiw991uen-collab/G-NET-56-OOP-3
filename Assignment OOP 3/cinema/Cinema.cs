namespace Assignment_OOP_3.Cinema
{
    public class Cinema
    {
        private Projector projector;
        private Ticket[] tickets;
        private int TicketSize;
        public string CinemaName { get; set; }

        public Cinema(string cinemaName) 
        {
            CinemaName = cinemaName;
            projector = new Projector();
            tickets = new Ticket[20];
            TicketSize = 0;
        }
        public void AddTicket(Ticket t) 
        {
            if (TicketSize < 20) 
            {
                tickets[TicketSize] = t;
                TicketSize++;
            }
            else 
            {
                Console.WriteLine("Cinema is full! Cannot add more tickets");
            }
        }

        public void PrintAllTickets() 
        {
            Console.WriteLine("========== All Tickets ==========");

            for (int i = 0; i < TicketSize; i++) 
            {
                Console.WriteLine(tickets[i]);
            }
        }

        public void OpenCinema() 
        {
            Console.WriteLine($"========== {CinemaName} opened ==========");
            projector.Start();
            Console.WriteLine();
        }
        public void CloseCinema() 
        {
            Console.WriteLine($"========== {CinemaName} closed ==========");
            projector.Stop();
        }
    }
}
