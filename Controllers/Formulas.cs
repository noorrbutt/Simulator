using Microsoft.AspNetCore.Mvc;

namespace QueuingModelSimulator.Controllers
{
    // The formulas of all six models, used by both pages.
    public partial class QueueController : Controller
    {
        private void ApplyFormulas(string model, double lambda, double mu, int servers,
            double arrivalVar, double serviceVar,
            out double ca2, out double cs2, out double? p0, out double? probWait)
        {
            ca2 = arrivalVar * lambda * lambda;
            cs2 = serviceVar * mu * mu;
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
                else if (model == "mm1")
                {
                    stable = true;
                    p0 = 1 - rho;
                    probWait = rho;
                    l = rho / (1 - rho);
                    lq = rho * rho / (1 - rho);
                    w = 1 / (mu - lambda);
                    wq = rho / (mu - lambda);
                }
                else if (model == "mms")
                {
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

                    p0 = 1 / (sum + last);
                    probWait = last / (sum + last);
                    double wqMMc = probWait.Value / (servers * mu - lambda);

                    wq = wqMMc;

                    w = wq + 1 / mu;
                    lq = lambda * wq;
                    l = lambda * w;
                }
                else if (model == "mg1")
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
                else if (model == "gg1")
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
                else if (model == "ggs")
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

                    p0 = 1 / (sum + last);
                    probWait = last / (sum + last);
                    double wqMMc = probWait.Value / (servers * mu - lambda);

                    wq = wqMMc * (ca2 + cs2) / 2;

                    w = wq + 1 / mu;
                    lq = lambda * wq;
                    l = lambda * w;
                }
                else if (model == "mgs")
                {
                    // Allen-Cunneen with Ca2 = 1 (approximation)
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

                    p0 = 1 / (sum + last);
                    probWait = last / (sum + last);
                    double wqMMc = probWait.Value / (servers * mu - lambda);

                    wq = wqMMc * (1 + cs2) / 2;

                    w = wq + 1 / mu;
                    lq = lambda * wq;
                    l = lambda * w;
                }
            }

            ViewData["Stable"] = stable;
            ViewData["Message"] = message;
            ViewData["Rho"] = rho;
            ViewData["L"] = l;
            ViewData["Lq"] = lq;
            ViewData["W"] = w;
            ViewData["Wq"] = wq;
        }
    }
}
