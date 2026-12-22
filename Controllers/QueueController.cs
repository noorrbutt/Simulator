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
            QueueModelInfo info = catalog.Find(input.Model);
            if (info == null) return NotFound();

            bool random = input.Source == "random";
            int servers = info.MultiServer ? input.Servers : 1;
            if (servers < 1 || servers > 30 || input.Customers < 1 || input.Customers > 2000
                || input.Levels < 2 || input.Levels > 5)
            {
                page.Error = "Use 1 to 30 counters, 1 to 2000 customers and 2 to 5 priority levels.";
                return View(page);
            }

            var p = new QueueParameters { Servers = servers };
            if (random)
            {
                p.ArrivalDist = info.ArrivalGeneral ? input.ArrivalDist : "exponential";
                p.ServiceDist = info.ServiceGeneral ? input.ServiceDist : "exponential";
                bool a = DistributionHelper.Moments(p.ArrivalDist, "params", "rate",
                    input.A1 ?? 0, input.A2 ?? 0, out double am, out double av);
                bool s = DistributionHelper.Moments(p.ServiceDist, "params", "time",
                    input.S1 ?? 0, input.S2 ?? 0, out double sm, out double sv);
                if (!a || !s || am > 500)
                {
                    page.Error = "Enter valid positive values (uniform needs maximum greater than minimum; arrival gap at most 500 minutes).";
                    return View(page);
                }
                p.Lambda = 1 / am; p.ArrivalVar = av;
                p.Mu = 1 / sm; p.ServiceVar = sv;
            }
            else   // lambda, mu and variances measured from the CSV
            {
                DataSummary d = data.GetSummary("All", "All");
                p.Lambda = d.Lambda; p.Mu = d.Mu;
                p.ArrivalVar = (info.ArrivalGeneral ? d.ArrivalCv2 : 1) / (d.Lambda * d.Lambda);
                p.ServiceVar = (info.ServiceGeneral ? d.ServiceCv2 : 1) / (d.Mu * d.Mu);
            }

            var customers = simulator.Create(input, info, p, new Random(), data.Records());
            bool separate = input.Lines == "separate" && servers > 1;
            page.Result = simulator.Serve(customers, servers, separate, input.Priority);
            if (input.Priority != "none")
                page.Plain = simulator.Serve(customers, servers, separate, "none");
            page.Formula = info.Calculator.Calculate(p);
            return View(page);
        }
    }
}
