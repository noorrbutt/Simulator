using Microsoft.AspNetCore.Mvc;

namespace QueuingModelSimulator.Controllers
{
    // M/G/1 calculator
    public partial class QueueController : Controller
    {
        // Arrivals: exponential only (M).  Service: chosen distribution (G).
        private void CalculateMG1(double? A1, double? A2, double? S1, double? S2, string ExpMode, string ServiceDist, string ServiceFormat)
        {
            int servers = 1;                                      // single server
            double lambda = 0, mu = 0, arrivalVar = 0, serviceVar = 0;

            // step 1: rate and variance from the typed values
            ReadCalculatorTime(A1, A2, "exponential", "params", ExpMode, ref lambda, ref arrivalVar);
            ReadCalculatorTime(S1, S2, ServiceDist, ServiceFormat, ExpMode, ref mu, ref serviceVar);

            // step 2: the M/G/1 formulas (below)
            double? p0, probWait;
            MG1Formulas(lambda, mu, servers, arrivalVar, serviceVar, out p0, out probWait);

            // step 3: send the numbers to the page
            ShowCalculatorNumbers(lambda, mu, servers, arrivalVar, serviceVar, p0, probWait);
        }

        // M/G/1 formulas, used by the calculator and by the simulator page
        private void MG1Formulas(double lambda, double mu, int servers, double arrivalVar, double serviceVar,
            out double? p0, out double? probWait)
        {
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
                    // Pollaczek-Khinchine
                    stable = true;
                    p0 = 1 - rho;
                    probWait = rho;
                    double variance = cs2 / (mu * mu);
                    double queue = (lambda * lambda * variance + rho * rho) / (2 * (1 - rho));
                    wq = queue / lambda;

                    w = wq + 1 / mu;
                    lq = lambda * wq;
                    l = lambda * w;
                }
            }

            ShowResults(stable, message, rho, l, lq, w, wq);
        }
    }
}
