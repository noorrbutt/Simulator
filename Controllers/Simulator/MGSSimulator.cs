using Microsoft.AspNetCore.Mvc;

namespace QueuingModelSimulator.Controllers
{
    // M/G/S simulator
    public partial class QueueController : Controller
    {
        // Arrivals: exponential gaps (M). The Poisson table sets the number of customers.
        // Service: chosen distribution (G).
        private void SimulateMGS(int? Customers, double? A1, double? A2, double? S1, double? S2, int Servers, string ServiceDist, string Priority, int Levels)
        {
            int servers = Servers;                 // number typed by the user
            bool useTable = true;                 // count comes from the Poisson table

            // step 1: check inputs, create the customers and serve them (see RunSimulation.cs)
            double lambda, mu, arrivalVar, serviceVar;
            bool done = RunSimulation(Customers, A1, A2, S1, S2, "exponential", ServiceDist,
                useTable, servers, Priority, Levels,
                out lambda, out mu, out arrivalVar, out serviceVar);

            // step 2: the M/G/S formulas (see MGSCalculator.cs)
            if (done)
            {
                MGSFormulas(lambda, mu, servers, arrivalVar, serviceVar, out _, out _);
            }
        }
    }
}
