namespace QueuingModelSimulator.Models
{
    // Calculator tab form. All times are in minutes.
    public class QueueInput
    {
        public string Model { get; set; } = "mm1";
        public string ExpMode { get; set; } = "time";       // time or rate
        public string ArrivalDist { get; set; } = "exponential";
        public string ServiceDist { get; set; } = "gamma";
        public string ArrivalFormat { get; set; } = "params";
        public string ServiceFormat { get; set; } = "params";
        public double? A1 { get; set; }
        public double? A2 { get; set; }
        public double? S1 { get; set; }
        public double? S2 { get; set; }
        public int? Servers { get; set; }
        public string Unit { get; set; } = "min";        // unit of typed values: sec, min, hr
        public string ShowUnit { get; set; } = "same";   // unit of results
    }

    // Simulation tab form
    public class SimInput
    {
        public double Lambda { get; set; } = 1.29;        // customers per minute
        public double MeanService { get; set; } = 2.73;   // minutes
        public int Servers { get; set; } = 2;
        public string Source { get; set; } = "csv";       // csv or random
        public int? Customers { get; set; }               // empty = all (csv) or 20 (random)
        public string Unit { get; set; } = "min";         // unit of results
    }
}