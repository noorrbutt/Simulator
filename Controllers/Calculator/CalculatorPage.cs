using Microsoft.AspNetCore.Mvc;

namespace QueuingModelSimulator.Controllers
{
    // Calculator page: receives the form and picks the model.
    public partial class QueueController : Controller
    {
        [HttpGet]
        [ActionName("Calculator")]
        public IActionResult CalculatorPage()
        {
            ViewData["Model"] = "mm1";
            ViewData["ArrivalMode"] = "time";
            ViewData["ServiceMode"] = "time";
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
            string Model = "mm1", string ArrivalMode = "time", string ServiceMode = "time",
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
            ViewData["ArrivalMode"] = ArrivalMode;
            ViewData["ServiceMode"] = ServiceMode;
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

            // each model has its own file in this folder
            if (model == "mm1")
            {
                CalculateMM1(A1, A2, S1, S2, ArrivalMode, ServiceMode);
            }
            else if (model == "mms")
            {
                CalculateMMS(A1, A2, S1, S2, Servers, ArrivalMode, ServiceMode);
            }
            else if (model == "mg1")
            {
                CalculateMG1(A1, A2, S1, S2, ArrivalMode, ServiceMode, ServiceDist, ServiceFormat);
            }
            else if (model == "gg1")
            {
                CalculateGG1(A1, A2, S1, S2, ArrivalMode, ServiceMode, ArrivalDist, ArrivalFormat, ServiceDist, ServiceFormat);
            }
            else if (model == "ggs")
            {
                CalculateGGS(A1, A2, S1, S2, Servers, ArrivalMode, ServiceMode, ArrivalDist, ArrivalFormat, ServiceDist, ServiceFormat);
            }
            else if (model == "mgs")
            {
                CalculateMGS(A1, A2, S1, S2, Servers, ArrivalMode, ServiceMode, ServiceDist, ServiceFormat);
            }

            return View();
        }

        // shared by the six calculator files
        private void ShowFormulaInputs(double lambda, double mu, int servers,
            double arrivalVar, double serviceVar, double? p0, double? probWait)
        {
            ViewData["HasResult"] = true;
            ViewData["Lambda"] = lambda;
            ViewData["Mu"] = mu;
            ViewData["ResultServers"] = servers;
            ViewData["Ca2"] = arrivalVar * lambda * lambda;
            ViewData["Cs2"] = serviceVar * mu * mu;
            ViewData["P0"] = p0;
            ViewData["ProbWait"] = probWait;
        }

        // shared by the six model formulas
        private void ShowResults(bool stable, string message, double rho, double l, double lq, double w, double wq)
        {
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