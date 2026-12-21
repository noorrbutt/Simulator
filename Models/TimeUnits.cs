namespace QueuingModelSimulator.Models
{
    public static class TimeUnits
    {
        public static double Seconds(string unit) => unit == "sec" ? 1 : unit == "hr" ? 3600 : 60;
        // Multiply a TIME by this to convert it (divide a RATE by it)
        public static double Factor(string from, string to) => Seconds(from) / Seconds(to);
    }
}
