using Microsoft.AspNetCore.Mvc;

namespace QueuingModelSimulator.Controllers
{
    // M/G/1 simulator
    public partial class QueueController : Controller
    {
        // Arrivals: exponential gaps (M). The Poisson table sets the number of customers.
        // Service: chosen distribution (G).
        private void SimulateMG1(int? Customers, double? A1, double? A2, double? S1, double? S2, string ServiceDist, string Priority, int Levels)
        {
            int servers = 1;                       // single server
            bool useTable = true;                 // count comes from the Poisson table

            // step 1: check inputs, create the customers and serve them (see RunSimulation.cs)
            double lambda, mu, arrivalVar, serviceVar;
            bool done = RunSimulation(Customers, A1, A2, S1, S2, "exponential", ServiceDist,
                useTable, servers, Priority, Levels,
                out lambda, out mu, out arrivalVar, out serviceVar);

            // step 2: the M/G/1 formulas (see MG1Calculator.cs)
            if (done)
            {
                MG1Formulas(lambda, mu, servers, arrivalVar, serviceVar, out _, out _);
            }
        }
    }
}
