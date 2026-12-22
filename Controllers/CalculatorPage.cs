using Microsoft.AspNetCore.Mvc;

namespace QueuingModelSimulator.Controllers
{
    // Calculator page: receives the form and shows the answers.
    public partial class QueueController : Controller
    {
        [HttpGet]
        [ActionName("Calculator")]
        public IActionResult CalculatorPage()
        {
            ViewData["Model"] = "mm1";
            ViewData["ExpMode"] = "time";
            ViewData["ArrivalDist"] = "exponential";
            ViewData["ServiceDist"] = "gamma";
            ViewData["ArrivalFormat"] = "params";
            ViewData["ServiceFormat"] = "params";
            ViewData["Unit"] = "min";
            ViewData["ShowUnit"] = "same";
            return View();
        }

        [HttpPost]
        public IActionResult Calculator(double? A1, double? A2, double? S1, double? S2, int? Servers,
            string Model = "mm1", string ExpMode = "time",
            string ArrivalDist = "exponential", string ServiceDist = "gamma",
            string ArrivalFormat = "params", string ServiceFormat = "params",
            string Unit = "min", string ShowUnit = "same")
        {
            string model = Model;
            if (model != "mm1" && model != "mms" && model != "mg1" && model != "gg1" && model != "mgs" && model != "ggs")
            {
                return NotFound();
            }

            // keep what was typed, so the form shows it again
            ViewData["Model"] = model;
            ViewData["ExpMode"] = ExpMode;
            ViewData["ArrivalDist"] = ArrivalDist;
            ViewData["ServiceDist"] = ServiceDist;
            ViewData["ArrivalFormat"] = ArrivalFormat;
            ViewData["ServiceFormat"] = ServiceFormat;
            ViewData["Unit"] = Unit;
            ViewData["ShowUnit"] = ShowUnit;
            ViewData["A1"] = A1;
            ViewData["A2"] = A2;
            ViewData["S1"] = S1;
            ViewData["S2"] = S2;
            ViewData["Servers"] = Servers;

            // only the "G" sides may choose a distribution
            if (model != "gg1" && model != "ggs")
            {
                ArrivalDist = "exponential";
            }
            if (model == "mm1" || model == "mms")
            {
                ServiceDist = "exponential";
            }

            int servers = 1;
            if (model == "mms" || model == "ggs" || model == "mgs")
            {
                servers = Math.Clamp(Servers ?? 0, 0, 200);
            }

            double lambda = 0, mu = 0, arrivalVar = 0, serviceVar = 0;

            // ----- Arrival and service time (see CalculatorInput.cs) -----
            ReadCalculatorTime(A1, A2, ArrivalDist, ArrivalFormat, ExpMode, ref lambda, ref arrivalVar);
            ReadCalculatorTime(S1, S2, ServiceDist, ServiceFormat, ExpMode, ref mu, ref serviceVar);

            // ----- formulas (see Formulas.cs) -----
            double ca2, cs2;
            double? p0, probWait;
            ApplyFormulas(model, lambda, mu, servers, arrivalVar, serviceVar, out ca2, out cs2, out p0, out probWait);

            ViewData["HasResult"] = true;
            ViewData["Lambda"] = lambda;
            ViewData["Mu"] = mu;
            ViewData["ResultServers"] = servers;
            ViewData["Ca2"] = ca2;
            ViewData["Cs2"] = cs2;
            ViewData["P0"] = p0;
            ViewData["ProbWait"] = probWait;
            return View();
        }
    }
}
