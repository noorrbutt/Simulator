namespace QueuingModelSimulator.Services
{
    public static class DistributionHelper
    {
        // Turns the typed values into mean and variance. Returns false if invalid.
        public static bool Moments(string dist, string format, string expMode, double x, double y, out double mean, out double variance)
        {
            mean = x; variance = 0;
            if (dist == "exponential")
            {
                if (x <= 0) return false;
                mean = expMode == "rate" ? 1 / x : x;
                variance = mean * mean;
                return true;
            }
            if (format == "var") variance = y;
            else if (format == "cv") variance = x * x * y;
            else if (dist == "gamma") { mean = x * y; variance = x * y * y; }      // x = K, y = theta
            else if (dist == "normal") variance = y * y;                           // y = sd
            else { mean = (x + y) / 2; variance = (y - x) * (y - x) / 12; return x >= 0 && y > x; }
            return mean > 0 && y >= 0 && (format != "params" || dist != "gamma" || (x > 0 && y > 0));
        }

        static double Normal01(Random r) =>
            Math.Sqrt(-2 * Math.Log(1 - r.NextDouble())) * Math.Cos(2 * Math.PI * r.NextDouble());

        // Marsaglia-Tsang method
        static double Gamma(Random r, double k)
        {
            if (k < 1) return Gamma(r, k + 1) * Math.Pow(1 - r.NextDouble(), 1 / k);
            double d = k - 1.0 / 3, c = 1 / Math.Sqrt(9 * d);
            while (true)
            {
                double z = Normal01(r), v = Math.Pow(1 + c * z, 3);
                if (v > 0 && Math.Log(1 - r.NextDouble()) < z * z / 2 + d - d * v + d * Math.Log(v)) return d * v;
            }
        }

        public static double NextTime(Random r, string dist, double mean, double variance)
        {
            if (dist == "exponential") return -mean * Math.Log(1 - r.NextDouble());
            if (variance <= 0) return mean;
            if (dist == "gamma") return Gamma(r, mean * mean / variance) * variance / mean;
            if (dist == "normal") return Math.Max(0, mean + Math.Sqrt(variance) * Normal01(r));
            double half = Math.Sqrt(3 * variance);
            return Math.Max(0, mean - half + 2 * half * r.NextDouble());
        }
    }
}
