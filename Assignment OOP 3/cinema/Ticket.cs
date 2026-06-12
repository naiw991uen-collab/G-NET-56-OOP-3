namespace Assignment_OOP_3.Cinema
{
    public class Ticket
    {
        public string MovieName { get; set; }
        public int TicketId { get; private set; }
        private decimal price;
        private static int TotalCount = 0;

        public decimal Price
        {
            get
            {
                return price;
            }
            set 
            {
                if (value <= 0) 
                {
                    Console.WriteLine("Price must be grater than 0");
                }
                price = value;
            }

        } 

        public decimal PriceAfterTax 
        { 
            get 
            { 
                return price * 1.14m;
            } 
        }

        public Ticket (string movieName,decimal price)
        {
            MovieName = movieName;
            Price = price;
            TotalCount++;
            TicketId = TotalCount;
        }

        public static int GetTotalTickets() 
        {
            return TotalCount;
        }

        public override string ToString()
        {
            return $"Ticket #{TicketId} | {MovieName} | Price: {price} EGP | After Tax: {PriceAfterTax:F2} EGP";
        }
    }
}
