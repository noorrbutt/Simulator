namespace QueuingModelSimulator.Models
{
    public class SimCustomer
    {
        public int Number { get; set; }
        public int Server { get; set; }
        public double? Gap { get; set; }            // inter-arrival time
        public bool Estimated { get; set; }         // service missing in CSV
        public double? RecordedWait { get; set; }   // wait written in CSV
        public double Arrival { get; set; }
        public double Start { get; set; }
        public double Service { get; set; }
        public double End => Start + Service;
        public double Wait => Start - Arrival;
        public double Turnaround => End - Arrival;
    }

    public class CounterStat
    {
        public int Number { get; set; }
        public int Served { get; set; }
        public double Busy { get; set; }
        public double Share { get; set; }        // of all service time
        public double BusyOfTime { get; set; }   // of simulation time
        public int LongestLine { get; set; }
    }

    public class SimulationResult
    {
        public List<SimCustomer> Customers { get; set; } = new List<SimCustomer>();
        public List<CounterStat> Counters { get; set; } = new List<CounterStat>();
        public List<double[]> QueueSteps { get; set; } = new List<double[]>();
        public double TotalTime, AvgInterArrival, AvgService, Wq, W, Lq, L;
        public int Waited, MaxQueue;
        public double Utilization;
    }
}