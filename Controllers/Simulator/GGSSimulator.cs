using Microsoft.AspNetCore.Mvc;

namespace QueuingModelSimulator.Controllers
{
    // G/G/S simulator
    public partial class QueueController : Controller
    {
        // Arrivals: chosen distribution, number of customers typed by the user.
        // Service: chosen distribution (G).
        private void SimulateGGS(int? Customers, double? A1, double? A2, double? S1, double? S2, int Servers, string ArrivalDist, string ServiceDist, string Priority, int Levels)
        {
            int servers = Servers;                 // number typed by the user
            bool useTable = false;                // no Poisson table for G arrivals

            // step 1: check inputs, create the customers and serve them (see RunSimulation.cs)
            double lambda, mu, arrivalVar, serviceVar;
            bool done = RunSimulation(Customers, A1, A2, S1, S2, ArrivalDist, ServiceDist,
                useTable, servers, Priority, Levels,
                out lambda, out mu, out arrivalVar, out serviceVar);

            // step 2: the G/G/S formulas (see GGSCalculator.cs)
            if (done)
            {
                GGSFormulas(lambda, mu, servers, arrivalVar, serviceVar, out _, out _);
            }
        }
    }
}
