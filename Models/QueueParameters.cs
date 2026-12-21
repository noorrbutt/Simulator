namespace QueuingModelSimulator.Models
{
    // All times are in MINUTES
    public class QueueParameters
    {
        public double Lambda { get; set; }
        public double Mu { get; set; }
        public int Servers { get; set; } = 1;
        public string ArrivalDist { get; set; } = "exponential";
        public string ServiceDist { get; set; } = "exponential";
        public double ArrivalVar { get; set; }
        public double ServiceVar { get; set; }
        public double Ca2 => ArrivalVar * Lambda * Lambda;
        public double Cs2 => ServiceVar * Mu * Mu;
    }
}
