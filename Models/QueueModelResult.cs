namespace QueuingModelSimulator.Models
{
    // Answers from the formulas
    public class QueueModelResult
    {
        public double Lambda { get; set; }
        public double Mu { get; set; }
        public int Servers { get; set; }
        public double Ca2 { get; set; }
        public double Cs2 { get; set; }

        public bool IsStable { get; set; }    // true only when rho < 1
        public string Message { get; set; }   // error text if not stable

        public double Rho { get; set; }       // utilization of each server
        public double? P0 { get; set; }       // probability system is empty (if known)
        public double? ProbWait { get; set; } // probability a customer has to wait (if known)
        public double L { get; set; }         // avg customers in system
        public double Lq { get; set; }        // avg customers in queue
        public double W { get; set; }         // avg time in system (minutes)
        public double Wq { get; set; }        // avg wait in queue (minutes)

        // P(n) for n = 0..10 (only for exact M/M/1 and M/M/S)
        public List<double> Pn { get; set; } = new List<double>();
    }
}
