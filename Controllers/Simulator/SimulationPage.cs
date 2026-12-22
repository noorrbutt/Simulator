using Microsoft.AspNetCore.Mvc;

namespace QueuingModelSimulator.Controllers
{
    // Simulator page: receives the form and picks the model.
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

            // each model has its own file in this folder
            if (model == "mm1")
            {
                SimulateMM1(Customers, A1, A2, S1, S2, Priority, Levels);
            }
            else if (model == "mms")
            {
                SimulateMMS(Customers, A1, A2, S1, S2, Servers, Priority, Levels);
            }
            else if (model == "mg1")
            {
                SimulateMG1(Customers, A1, A2, S1, S2, ServiceDist, Priority, Levels);
            }
            else if (model == "gg1")
            {
                SimulateGG1(Customers, A1, A2, S1, S2, ArrivalDist, ServiceDist, Priority, Levels);
            }
            else if (model == "ggs")
            {
                SimulateGGS(Customers, A1, A2, S1, S2, Servers, ArrivalDist, ServiceDist, Priority, Levels);
            }
            else if (model == "mgs")
            {
                SimulateMGS(Customers, A1, A2, S1, S2, Servers, ServiceDist, Priority, Levels);
            }

            return View();
        }
    }
}
