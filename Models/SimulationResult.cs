namespace QueuingModelSimulator.Models
{
    public class SimCustomer
    {
        public int Number { get; set; }
        public int Server { get; set; }
        public string Day { get; set; }             // CSV date
        public double? Gap { get; set; }            // inter-arrival time
        public bool Estimated { get; set; }         // service missing in CSV
        public double? RecordedWait { get; set; }   // wait written in CSV
        public double Arrival { get; set; }
        public double Start { get; set; }           // first time service begins
        public double End { get; set; }
        public int Priority { get; set; }           // 1 = highest, 0 = not used
        public int Interrupted { get; set; }        // times pushed out (preemptive)
        public double Service { get; set; }
        public double Wait { get; set; }            // total time spent waiting
        public double Remaining { get; set; }
        public double Since { get; set; }           // start of current wait or service
        public double Turnaround => End - Arrival;
    }

    // One uninterrupted piece of service (one bar in the Gantt chart)
    public record Segment(int Customer, int Server, double Start, double End);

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
        public List<Segment> Segments { get; set; } = new List<Segment>();
        public List<double[]> QueueSteps { get; set; } = new List<double[]>();
        public double TotalTime, AvgInterArrival, AvgService, Wq, W, Lq, L;
        public int Waited, MaxQueue;
        public double Utilization;
    }
}