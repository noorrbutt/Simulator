using Microsoft.AspNetCore.Mvc;

namespace QueuingModelSimulator.Controllers
{
    // G/G/S calculator
    public partial class QueueController : Controller
    {
        // Arrivals: chosen distribution (G).  Service: chosen distribution (G).
        private void CalculateGGS(double? A1, double? A2, double? S1, double? S2, int? Servers, string ArrivalMode, string ServiceMode, string ArrivalDist, string ArrivalFormat, string ServiceDist, string ServiceFormat)
        {
            int servers = Math.Clamp(Servers ?? 0, 0, 200);   // number typed by the user
            double lambda = 0, mu = 0, arrivalVar = 0, serviceVar = 0;

            // step 1: rate and variance from the typed values
            ReadCalculatorTime(A1, A2, ArrivalDist, ArrivalFormat, ArrivalMode, ref lambda, ref arrivalVar);
            ReadCalculatorTime(S1, S2, ServiceDist, ServiceFormat, ServiceMode, ref mu, ref serviceVar);

            // step 2: the G/G/S formulas (below)
            double? p0, probWait;
            GGSFormulas(lambda, mu, servers, arrivalVar, serviceVar, out p0, out probWait);
        }

        // G/G/S formulas, used by the calculator and by the simulator page
        private void GGSFormulas(double lambda, double mu, int servers, double arrivalVar, double serviceVar,
            out double? p0, out double? probWait)
        {
            double ca2 = arrivalVar * lambda * lambda;
            double cs2 = serviceVar * mu * mu;
            bool stable = false;
            string message = null;
            double rho = 0, l = 0, lq = 0, w = 0, wq = 0;
            p0 = null;
            probWait = null;

            if (lambda <= 0 || mu <= 0 || servers < 1)
            {
                message = "Lambda, Mu and number of servers must be greater than 0.";
            }
            else
            {
                rho = lambda / (servers * mu);

                if (rho >= 1)
                {
                    message = "System is not stable (rho >= 1). Arrivals are faster than the servers can handle.";
                }
                else
                {
                    // Allen-Cunneen (approximation)
                    stable = true;

                    // Erlang C  (a = lambda / mu)
                    double a = lambda / mu;
                    double sum = 0;
                    double term = 1;
                    for (int k = 0; k < servers; k++)      // sum of a^k / k!  for k = 0 .. c-1
                    {
                        sum = sum + term;
                        term = term * a / (k + 1);
                    }
                    double last = 1;
                    for (int k = 1; k <= servers; k++)     // a^c / c!
                    {
                        last = last * a / k;
                    }
                    last = last / (1 - a / servers);
                    ViewData["ErlangSum"] = sum;
                    ViewData["ErlangLast"] = last;

                    p0 = 1 / (sum + last);
                    probWait = last / (sum + last);
                    double wqMMc = probWait.Value / (servers * mu - lambda);
                    ViewData["WqMMc"] = wqMMc;

                    wq = wqMMc * (ca2 + cs2) / 2;

                    w = wq + 1 / mu;
                    lq = lambda * wq;
                    l = lambda * w;
                }
            }

            ShowResults(stable, message, rho, l, lq, w, wq);
            ShowFormulaInputs(lambda, mu, servers, arrivalVar, serviceVar, p0, probWait);
        }
    }
}