using Microsoft.AspNetCore.Mvc;

namespace QueuingModelSimulator.Controllers
{
    // G/G/1 calculator
    public partial class QueueController : Controller
    {
        // Arrivals: chosen distribution (G).  Service: chosen distribution (G).
        private void CalculateGG1(double? A1, double? A2, double? S1, double? S2, string ExpMode, string ArrivalDist, string ArrivalFormat, string ServiceDist, string ServiceFormat)
        {
            int servers = 1;                                      // single server
            double lambda = 0, mu = 0, arrivalVar = 0, serviceVar = 0;

            // step 1: rate and variance from the typed values
            ReadCalculatorTime(A1, A2, ArrivalDist, ArrivalFormat, ExpMode, ref lambda, ref arrivalVar);
            ReadCalculatorTime(S1, S2, ServiceDist, ServiceFormat, ExpMode, ref mu, ref serviceVar);

            // step 2: the G/G/1 formulas (below)
            double? p0, probWait;
            GG1Formulas(lambda, mu, servers, arrivalVar, serviceVar, out p0, out probWait);

            // step 3: send the numbers to the page
            ShowCalculatorNumbers(lambda, mu, servers, arrivalVar, serviceVar, p0, probWait);
        }

        // G/G/1 formulas, used by the calculator and by the simulator page
        private void GG1Formulas(double lambda, double mu, int servers, double arrivalVar, double serviceVar,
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
                    // Marchal (approximation)
                    stable = true;
                    p0 = 1 - rho;
                    probWait = rho;
                    wq = rho * rho * (1 + cs2) * (ca2 + rho * rho * cs2)
                        / (2 * (1 - rho) * (1 + rho * rho * cs2)) / lambda;

                    w = wq + 1 / mu;
                    lq = lambda * wq;
                    l = lambda * w;
                }
            }

            ShowResults(stable, message, rho, l, lq, w, wq);
        }
    }
}
