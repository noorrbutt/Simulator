using Microsoft.AspNetCore.Mvc;

namespace QueuingModelSimulator.Controllers
{
    // One random time from the chosen distribution (used for arrivals and service).
    public partial class QueueController : Controller
    {
        private static double RandomTime(string dist, double rate, double timeVar, Random random)
        {
            double duration;
            if (dist == "exponential")
            {
                duration = -(1 / rate) * Math.Log(1 - random.NextDouble());
            }
            else if (timeVar <= 0)
            {
                duration = (1 / rate);
            }
            else if (dist == "gamma")
            {
                // Marsaglia-Tsang method
                double shape = (1 / rate) * (1 / rate) / timeVar;
                double k = shape;
                if (shape < 1)
                {
                    k = shape + 1;
                }
                double d = k - 1.0 / 3, c = 1 / Math.Sqrt(9 * d);
                double draw;
                while (true)
                {
                    double z = Math.Sqrt(-2 * Math.Log(1 - random.NextDouble())) * Math.Cos(2 * Math.PI * random.NextDouble());
                    double v = Math.Pow(1 + c * z, 3);
                    if (v > 0 && Math.Log(1 - random.NextDouble()) < z * z / 2 + d - d * v + d * Math.Log(v))
                    {
                        draw = d * v;
                        break;
                    }
                }
                if (shape < 1)
                {
                    draw = draw * Math.Pow(1 - random.NextDouble(), 1 / shape);
                }
                duration = draw * timeVar / (1 / rate);
            }
            else if (dist == "normal")
            {
                double z = Math.Sqrt(-2 * Math.Log(1 - random.NextDouble())) * Math.Cos(2 * Math.PI * random.NextDouble());
                duration = Math.Max(0, (1 / rate) + Math.Sqrt(timeVar) * z);
            }
            else
            {
                double half = Math.Sqrt(3 * timeVar);
                duration = Math.Max(0, (1 / rate) - half + 2 * half * random.NextDouble());
            }
            return duration;
        }
    }
}
