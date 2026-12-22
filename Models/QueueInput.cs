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

    // Simulator form. Times are in minutes.
    public class SimInput
    {
        public string Model { get; set; } = "mms";
        public string ArrivalDist { get; set; } = "exponential";
        public string ServiceDist { get; set; } = "exponential";
        // exponential: A1 = arrival rate, S1 = mean time. uniform: min, max.
        // gamma: shape, scale. normal: mean, standard deviation.
        public double? A1 { get; set; } = 0.313;   // from our data
        public double? A2 { get; set; }
        public double? S1 { get; set; } = 1.40;    // from our data
        public double? S2 { get; set; }
        public int Servers { get; set; } = 2;
        public int? Customers { get; set; }               // G arrivals only; empty = 20
        public string Priority { get; set; } = "none";    // none, nonpre or pre
        public int Levels { get; set; } = 3;              // 1 = highest priority
        public string Unit { get; set; } = "min";         // unit of results
    }
}
