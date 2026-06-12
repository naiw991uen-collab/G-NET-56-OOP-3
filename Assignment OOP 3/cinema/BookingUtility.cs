namespace Assignment_OOP_3.Cinema
{
    public class BookingUtility
    {
        public static int RefCounter = 0;
        public static double CalcGroupDiscount(int numberOfTickets, double pricePerTicket)
        {
            double totalPrice = numberOfTickets * pricePerTicket;
            if (numberOfTickets >= 5)
                return totalPrice * 0.90;
            return totalPrice;

        }

        public static string GenerateBookingReference()
        {
            RefCounter++;
            return $"BK-{RefCounter}";
        }
    }
}
