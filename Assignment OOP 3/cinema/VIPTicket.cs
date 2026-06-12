namespace Assignment_OOP_3.Cinema
{
    public class VIPTicket : Ticket
    {
        public bool LoungeAccess { get; set; }
        public decimal ServiceFee { get; set; } = 50m;

        public VIPTicket(string movieName, decimal price, bool loungeAccess) : base(movieName, price) 
        {
            LoungeAccess = loungeAccess;
        }

        public override string ToString()
        {
            string longStatus = LoungeAccess ? "Yes" : "No";
            return base.ToString() +  $" | Longe: {longStatus} | ServiceFee: {ServiceFee}";
        }
    }
}
