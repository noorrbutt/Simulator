using Microsoft.AspNetCore.Mvc;

namespace QueuingModelSimulator.Controllers
{
    // G/G/1 simulator
    public partial class QueueController : Controller
    {
        // Arrivals: chosen distribution, number of customers typed by the user.
        // Service: chosen distribution (G).
        private void SimulateGG1(int? Customers, double? A1, double? A2, double? S1, double? S2, string ArrivalDist, string ServiceDist, string Priority, int Levels)
        {
            int servers = 1;                       // single server
            bool useTable = false;                // no Poisson table for G arrivals

            // step 1: check inputs, create the customers and serve them (see RunSimulation.cs)
            double lambda, mu, arrivalVar, serviceVar;
            bool done = RunSimulation(Customers, A1, A2, S1, S2, ArrivalDist, ServiceDist,
                useTable, servers, Priority, Levels,
                out lambda, out mu, out arrivalVar, out serviceVar);

            // step 2: the G/G/1 formulas (see GG1Calculator.cs)
            if (done)
            {
                GG1Formulas(lambda, mu, servers, arrivalVar, serviceVar, out _, out _);
            }
        }
    }
}
