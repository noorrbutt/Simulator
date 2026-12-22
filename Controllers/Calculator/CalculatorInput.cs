using Microsoft.AspNetCore.Mvc;

namespace QueuingModelSimulator.Controllers
{
    // Calculator: turns the typed values into a rate and a variance.
    public partial class QueueController : Controller
    {
        // used once for the arrival side and once for the service side
        private static void ReadCalculatorTime(double? first, double? second, string dist, string format,
            string expMode, ref double rate, ref double timeVar)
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
                    if (expMode == "rate")
                    {
                        mean = 1 / x;
                    }
                    else
                    {
                        mean = x;
                    }
                    variance = mean * mean;
                }
            }
            else if (format == "var")
            {
                variance = y;
                if (mean > 0 && y >= 0)
                {
                    valid = true;
                }
            }
            else if (format == "cv")
            {
                variance = x * x * y;                 // CV^2 * mean^2
                if (mean > 0 && y >= 0)
                {
                    valid = true;
                }
            }
            else if (dist == "gamma")
            {
                mean = x * y;                         // x = K, y = theta
                variance = x * y * y;
                if (mean > 0 && y >= 0 && (format != "params" || (x > 0 && y > 0)))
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

            if (valid)
            {
                rate = 1 / mean;
                timeVar = variance;
            }
        }
    }
}
