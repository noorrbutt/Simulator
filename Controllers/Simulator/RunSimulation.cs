using Microsoft.AspNetCore.Mvc;

namespace QueuingModelSimulator.Controllers
{
    // Steps that are the same for all six simulators.
    public partial class QueueController : Controller
    {
        private bool RunSimulation(int? Customers, double? A1, double? A2, double? S1, double? S2,
            string ArrivalDist, string ServiceDist, bool useTable, int servers, string Priority, int Levels,
            out double lambda, out double mu, out double arrivalVar, out double serviceVar)
        {
            lambda = 0;
            mu = 0;
            arrivalVar = 0;
            serviceVar = 0;

            if (servers < 1 || servers > 30 || Customers < 1 || Customers > 2000 || Levels < 2 || Levels > 5)
            {
                ViewData["Error"] = "Use 1 to 30 counters, 1 to 2000 customers and 2 to 5 priority levels.";
                return false;
            }

            bool arrivalOk = false, serviceOk = false;
            double am = 0, sm = 0;

            // ----- Arrival and service time (see SimulationInput.cs) -----
            ReadSimulationTime(A1, A2, ArrivalDist, true, ref arrivalOk, ref am, ref arrivalVar);
            ReadSimulationTime(S1, S2, ServiceDist, false, ref serviceOk, ref sm, ref serviceVar);

            if (!arrivalOk || !serviceOk || am > 500)
            {
                ViewData["Error"] = "Enter valid positive values (uniform needs maximum greater than minimum; average arrival gap at most 500 minutes).";
                return false;
            }
            lambda = 1 / am;
            mu = 1 / sm;

            // create the customers (see CreateCustomers.cs)
            double?[] gap;
            double[] arrival, service;
            int[] level;
            CreateCustomers(Customers, Levels, useTable, ArrivalDist, ServiceDist, lambda, mu,
                arrivalVar, serviceVar, out gap, out arrival, out service, out level);

            // serve them, with and without priority (see ServeCustomers.cs)
            ServeCustomers(Priority, servers, gap, arrival, service, level);

            ViewData["HasResult"] = true;
            ViewData["Count"] = arrival.Length;
            ViewData["Gap"] = gap;
            ViewData["Arrival"] = arrival;
            ViewData["Service"] = service;
            return true;
        }
    }
}
