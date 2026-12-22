using Microsoft.AspNetCore.Mvc;

namespace QueuingModelSimulator.Controllers
{
    // Simulator page: receives the form and runs the steps in order.
    public partial class QueueController : Controller
    {
        [HttpGet]
        [ActionName("Simulation")]
        public IActionResult SimulationPage()
        {
            ViewData["Model"] = "mms";
            ViewData["ArrivalDist"] = "exponential";
            ViewData["ServiceDist"] = "exponential";
            ViewData["A1"] = (double?)0.313;   // from our data
            ViewData["S1"] = (double?)1.40;    // from our data
            ViewData["Servers"] = 2;
            ViewData["Priority"] = "none";
            ViewData["Levels"] = 3;
            ViewData["Unit"] = "min";
            return View();
        }

        [HttpPost]
        public IActionResult Simulation(int? Customers, double? A1, double? A2, double? S1, double? S2,
            string Model = "mms", string ArrivalDist = "exponential", string ServiceDist = "exponential",
            int Servers = 2,
            string Priority = "none", int Levels = 3, string Unit = "min")
        {
            string model = Model;

            // default values from our data, used only if the field was not sent at all
            if (!Request.Form.ContainsKey("A1"))
            {
                A1 = 0.313;
            }
            if (!Request.Form.ContainsKey("S1"))
            {
                S1 = 1.40;
            }

            ViewData["Model"] = model;
            ViewData["ArrivalDist"] = ArrivalDist;
            ViewData["ServiceDist"] = ServiceDist;
            ViewData["A1"] = A1;
            ViewData["A2"] = A2;
            ViewData["S1"] = S1;
            ViewData["S2"] = S2;
            ViewData["Servers"] = Servers;
            ViewData["Customers"] = Customers;
            ViewData["Priority"] = Priority;
            ViewData["Levels"] = Levels;
            ViewData["Unit"] = Unit;

            if (model != "mm1" && model != "mms" && model != "mg1" && model != "gg1" && model != "mgs" && model != "ggs")
            {
                return NotFound();
            }

            int servers = 1;
            if (model == "mms" || model == "ggs" || model == "mgs")
            {
                servers = Servers;
            }

            if (servers < 1 || servers > 30 || Customers < 1 || Customers > 2000 || Levels < 2 || Levels > 5)
            {
                ViewData["Error"] = "Use 1 to 30 counters, 1 to 2000 customers and 2 to 5 priority levels.";
                return View();
            }

            // only the "G" sides may choose a distribution
            if (model != "gg1" && model != "ggs")
            {
                ArrivalDist = "exponential";
            }
            if (model == "mm1" || model == "mms")
            {
                ServiceDist = "exponential";
            }

            bool arrivalOk = false, serviceOk = false;
            double am = 0, arrivalVar = 0, sm = 0, serviceVar = 0;

            // ----- Arrival and service time (see SimulationInput.cs) -----
            ReadSimulationTime(A1, A2, ArrivalDist, true, ref arrivalOk, ref am, ref arrivalVar);
            ReadSimulationTime(S1, S2, ServiceDist, false, ref serviceOk, ref sm, ref serviceVar);

            if (!arrivalOk || !serviceOk || am > 500)
            {
                ViewData["Error"] = "Enter valid positive values (uniform needs maximum greater than minimum; average arrival gap at most 500 minutes).";
                return View();
            }
            double lambda = 1 / am;
            double mu = 1 / sm;

            // ===== STEP 1: create the customers (see CreateCustomers.cs) =====
            bool useTable = model != "gg1" && model != "ggs";
            double?[] gap;
            double[] arrival, service;
            int[] level;
            CreateCustomers(Customers, Levels, useTable, ArrivalDist, ServiceDist, lambda, mu,
                arrivalVar, serviceVar, out gap, out arrival, out service, out level);
            int count = arrival.Length;

            // ===== STEP 2: serve the same customers (see ServeCustomers.cs) =====
            ServeCustomers(Priority, servers, gap, arrival, service, level);

            // ----- formulas (see Formulas.cs) -----
            ApplyFormulas(model, lambda, mu, servers, arrivalVar, serviceVar, out _, out _, out _, out _);

            ViewData["HasResult"] = true;
            ViewData["Count"] = count;
            ViewData["Gap"] = gap;
            ViewData["Arrival"] = arrival;
            ViewData["Service"] = service;
            return View();
        }
    }
}
