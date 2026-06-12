namespace Assignment_OOP_3.Cinema
{
    public class IMAXTicket : Ticket
    {
        public  bool Is3D { get; set; }

        public IMAXTicket(string movieName, decimal price, bool is3D) : base(movieName, price)
        {
            Is3D = is3D;
            if (Is3D)
            {
                this.Price += 30m;
            }
        }

        public override string ToString()
        {
            string Imax3DStatus = Is3D ? "Yes" : "No";
            return base.ToString() + $" | IMAX 3D: {Imax3DStatus}";
        }
    }
}
