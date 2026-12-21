namespace QueuingModelSimulator.Models
{
    // What we learn from the CSV file
    public class DataSummary
    {
        public int TotalArrivals { get; set; }        // everyone who walked in
        public double ObservedHours { get; set; }     // how long we watched
        public double Lambda { get; set; }            // arrivals per hour

        public int ServedCount { get; set; }          // customers with a valid service time
        public double AvgServiceSeconds { get; set; }
        public double ArrivalCv2 { get; set; }
        public double ServiceCv2 { get; set; }
        public double Mu { get; set; }                // services per hour

        public double ObservedAvgWaitMinutes { get; set; } // real wait seen in the data
    }
}
