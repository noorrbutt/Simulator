using Microsoft.AspNetCore.Mvc;
using QueuingModelSimulator.Models;
using QueuingModelSimulator.Services;

namespace QueuingModelSimulator.Controllers
{
    public class QueueController : Controller
    {
        private readonly DataService data;
        private readonly QueueCatalog catalog;
        private readonly QueueSimulator simulator;

        public QueueController(DataService data, QueueCatalog catalog, QueueSimulator simulator)
        {
            this.data = data;
            this.catalog = catalog;
            this.simulator = simulator;
        }

        [HttpGet]
        public IActionResult Calculator() => View(new QueuePageModel());

        [HttpPost]
        public IActionResult Calculator(QueueInput input)
        {
            QueueModelInfo info = catalog.Find(input.Model);
            if (info == null) return NotFound();

            var p = new QueueParameters();
            p.ArrivalDist = info.ArrivalGeneral ? input.ArrivalDist : "exponential";
            p.ServiceDist = info.ServiceGeneral ? input.ServiceDist : "exponential";
            p.Servers = info.MultiServer ? Math.Clamp(input.Servers ?? 0, 0, 200) : 1;

            double mean, variance;
            if (DistributionHelper.Moments(p.ArrivalDist, input.ArrivalFormat, input.ExpMode,
                    input.A1 ?? 0, input.A2 ?? 0, out mean, out variance))
            { p.Lambda = 1 / mean; p.ArrivalVar = variance; }
            if (DistributionHelper.Moments(p.ServiceDist, input.ServiceFormat, input.ExpMode,
                    input.S1 ?? 0, input.S2 ?? 0, out mean, out variance))
            { p.Mu = 1 / mean; p.ServiceVar = variance; }

            return View(new QueuePageModel { Input = input, Result = info.Calculator.Calculate(p) });
        }

        [HttpGet]
        public IActionResult Simulation() => View(new SimPageModel());

        [HttpPost]
        public IActionResult Simulation(SimInput input)
        {
            var page = new SimPageModel { Input = input };
            bool random = input.Source == "random";
            if (input.Servers < 1 || input.Servers > 30 || input.Customers < 1 || input.Customers > 2000
                || (random && (input.Lambda < 0.002 || input.MeanService <= 0)))
                page.Error = "Use 1 to 30 counters, 1 to 2000 customers, and positive rate and service time.";
            else
                page.Result = simulator.Run(input, new Random(), data.Records());
            return View(page);
        }
    }
}