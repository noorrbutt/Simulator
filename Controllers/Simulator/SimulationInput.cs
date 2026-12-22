using Microsoft.AspNetCore.Mvc;

namespace QueuingModelSimulator.Controllers
{
    // Simulator: turns the typed values into an average time and a variance.
    public partial class QueueController : Controller
    {
        // used once for the arrival side and once for the service side
        private static void ReadSimulationTime(double? first, double? second, string dist, bool isRate,
            ref bool ok, ref double average, ref double timeVar)
        {
            double x = first ?? 0;
            double y = second ?? 0;
            double mean = x;
            double variance = 0;
            bool valid = false;

            if (dist == "exponential")
            {
                if (x > 0)
                {
                    valid = true;
                    if (isRate)
                    {
                        mean = 1 / x;        // arrivals are typed as a rate
                    }
                    else
                    {
                        mean = x;            // service is typed as a time
                    }
                    variance = mean * mean;
                }
            }
            else if (dist == "gamma")
            {
                mean = x * y;                         // x = K, y = theta
                variance = x * y * y;
                if (mean > 0 && y >= 0 && (x > 0 && y > 0))
                {
                    valid = true;
                }
            }
            else if (dist == "normal")
            {
                variance = y * y;                     // y = standard deviation
                if (mean > 0 && y >= 0)
                {
                    valid = true;
                }
            }
            else
            {
                mean = (x + y) / 2;                   // uniform
                variance = (y - x) * (y - x) / 12;
                if (x >= 0 && y > x)
                {
                    valid = true;
                }
            }

            ok = valid;
            average = mean;
            timeVar = variance;
        }
    }
}
