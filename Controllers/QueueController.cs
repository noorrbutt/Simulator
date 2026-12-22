using Microsoft.AspNetCore.Mvc;

namespace QueuingModelSimulator.Controllers
{
    // ASP.NET needs a controller class to receive the page requests.
    // Everything inside is step by step code: variables, if/else, loops and formulas.
    public class QueueController : Controller
    {
        // ================= CALCULATOR =================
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

            // ----- Arrival time: mean and variance -----
            {
                double x = A1 ?? 0;
                double y = A2 ?? 0;
                double mean = x;
                double variance = 0;
                bool valid = false;

                if (ArrivalDist == "exponential")
                {
                    if (x > 0)
                    {
                        valid = true;
                        if (ExpMode == "rate")
                        {
                            mean = 1 / x;
                        }
                        else
                        {
                            mean = x;
                        }
                        variance = mean * mean;
                    }
                }
                else if (ArrivalFormat == "var")
                {
                    variance = y;
                    if (mean > 0 && y >= 0)
                    {
                        valid = true;
                    }
                }
                else if (ArrivalFormat == "cv")
                {
                    variance = x * x * y;                 // CV^2 * mean^2
                    if (mean > 0 && y >= 0)
                    {
                        valid = true;
                    }
                }
                else if (ArrivalDist == "gamma")
                {
                    mean = x * y;                         // x = K, y = theta
                    variance = x * y * y;
                    if (mean > 0 && y >= 0 && (ArrivalFormat != "params" || (x > 0 && y > 0)))
                    {
                        valid = true;
                    }
                }
                else if (ArrivalDist == "normal")
                {
                    variance = y * y;                     // y = standard deviation
                    if (mean > 0 && y >= 0)
                    {
                        valid = true;
                    }
                }
                else
                {
                    mean = (x + y) / 2;                   // uniform
                    variance = (y - x) * (y - x) / 12;
                    if (x >= 0 && y > x)
                    {
                        valid = true;
                    }
                }

                if (valid)
                {
                    lambda = 1 / mean;
                    arrivalVar = variance;
                }
            }

            // ----- Service time: mean and variance -----
            {
                double x = S1 ?? 0;
                double y = S2 ?? 0;
                double mean = x;
                double variance = 0;
                bool valid = false;

                if (ServiceDist == "exponential")
                {
                    if (x > 0)
                    {
                        valid = true;
                        if (ExpMode == "rate")
                        {
                            mean = 1 / x;
                        }
                        else
                        {
                            mean = x;
                        }
                        variance = mean * mean;
                    }
                }
                else if (ServiceFormat == "var")
                {
                    variance = y;
                    if (mean > 0 && y >= 0)
                    {
                        valid = true;
                    }
                }
                else if (ServiceFormat == "cv")
                {
                    variance = x * x * y;                 // CV^2 * mean^2
                    if (mean > 0 && y >= 0)
                    {
                        valid = true;
                    }
                }
                else if (ServiceDist == "gamma")
                {
                    mean = x * y;                         // x = K, y = theta
                    variance = x * y * y;
                    if (mean > 0 && y >= 0 && (ServiceFormat != "params" || (x > 0 && y > 0)))
                    {
                        valid = true;
                    }
                }
                else if (ServiceDist == "normal")
                {
                    variance = y * y;                     // y = standard deviation
                    if (mean > 0 && y >= 0)
                    {
                        valid = true;
                    }
                }
                else
                {
                    mean = (x + y) / 2;                   // uniform
                    variance = (y - x) * (y - x) / 12;
                    if (x >= 0 && y > x)
                    {
                        valid = true;
                    }
                }

                if (valid)
                {
                    mu = 1 / mean;
                    serviceVar = variance;
                }
            }

            // ----- formulas -----
            double ca2 = arrivalVar * lambda * lambda;
            double cs2 = serviceVar * mu * mu;
            bool stable = false;
            string message = null;
            double rho = 0, l = 0, lq = 0, w = 0, wq = 0;
            double? p0 = null, probWait = null;

            if (lambda <= 0 || mu <= 0 || servers < 1)
            {
                message = "Lambda, Mu and number of servers must be greater than 0.";
            }
            else
            {
                rho = lambda / (servers * mu);

                if (rho >= 1)
                {
                    message = "System is not stable (rho >= 1). Arrivals are faster than the servers can handle.";
                }
                else if (model == "mm1")
                {
                    stable = true;
                    p0 = 1 - rho;
                    probWait = rho;
                    l = rho / (1 - rho);
                    lq = rho * rho / (1 - rho);
                    w = 1 / (mu - lambda);
                    wq = rho / (mu - lambda);
                }
                else if (model == "mms")
                {
                    stable = true;

                    // Erlang C  (a = lambda / mu)
                    double a = lambda / mu;
                    double sum = 0;
                    double term = 1;
                    for (int k = 0; k < servers; k++)      // sum of a^k / k!  for k = 0 .. c-1
                    {
                        sum = sum + term;
                        term = term * a / (k + 1);
                    }
                    double last = 1;
                    for (int k = 1; k <= servers; k++)     // a^c / c!
                    {
                        last = last * a / k;
                    }
                    last = last / (1 - a / servers);

                    p0 = 1 / (sum + last);
                    probWait = last / (sum + last);
                    double wqMMc = probWait.Value / (servers * mu - lambda);

                    wq = wqMMc;

                    w = wq + 1 / mu;
                    lq = lambda * wq;
                    l = lambda * w;

                }
                else if (model == "mg1")
                {
                    // Pollaczek-Khinchine
                    stable = true;
                    p0 = 1 - rho;
                    probWait = rho;
                    double variance = cs2 / (mu * mu);
                    double queue = (lambda * lambda * variance + rho * rho) / (2 * (1 - rho));
                    wq = queue / lambda;

                    w = wq + 1 / mu;
                    lq = lambda * wq;
                    l = lambda * w;

                }
                else if (model == "gg1")
                {
                    // Marchal (approximation)
                    stable = true;
                    p0 = 1 - rho;
                    probWait = rho;
                    wq = rho * rho * (1 + cs2) * (ca2 + rho * rho * cs2)
                        / (2 * (1 - rho) * (1 + rho * rho * cs2)) / lambda;

                    w = wq + 1 / mu;
                    lq = lambda * wq;
                    l = lambda * w;

                }
                else if (model == "ggs")
                {
                    // Allen-Cunneen (approximation)
                    stable = true;

                    // Erlang C  (a = lambda / mu)
                    double a = lambda / mu;
                    double sum = 0;
                    double term = 1;
                    for (int k = 0; k < servers; k++)      // sum of a^k / k!  for k = 0 .. c-1
                    {
                        sum = sum + term;
                        term = term * a / (k + 1);
                    }
                    double last = 1;
                    for (int k = 1; k <= servers; k++)     // a^c / c!
                    {
                        last = last * a / k;
                    }
                    last = last / (1 - a / servers);

                    p0 = 1 / (sum + last);
                    probWait = last / (sum + last);
                    double wqMMc = probWait.Value / (servers * mu - lambda);

                    wq = wqMMc * (ca2 + cs2) / 2;

                    w = wq + 1 / mu;
                    lq = lambda * wq;
                    l = lambda * w;

                }
                else if (model == "mgs")
                {
                    // Allen-Cunneen with Ca2 = 1 (approximation)
                    stable = true;

                    // Erlang C  (a = lambda / mu)
                    double a = lambda / mu;
                    double sum = 0;
                    double term = 1;
                    for (int k = 0; k < servers; k++)      // sum of a^k / k!  for k = 0 .. c-1
                    {
                        sum = sum + term;
                        term = term * a / (k + 1);
                    }
                    double last = 1;
                    for (int k = 1; k <= servers; k++)     // a^c / c!
                    {
                        last = last * a / k;
                    }
                    last = last / (1 - a / servers);

                    p0 = 1 / (sum + last);
                    probWait = last / (sum + last);
                    double wqMMc = probWait.Value / (servers * mu - lambda);

                    wq = wqMMc * (1 + cs2) / 2;

                    w = wq + 1 / mu;
                    lq = lambda * wq;
                    l = lambda * w;

                }
            }

            ViewData["Stable"] = stable;
            ViewData["Message"] = message;
            ViewData["Rho"] = rho;
            ViewData["L"] = l;
            ViewData["Lq"] = lq;
            ViewData["W"] = w;
            ViewData["Wq"] = wq;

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

        // ================= SIMULATOR =================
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

            // ----- Arrival time: mean and variance -----
            {
                double x = A1 ?? 0;
                double y = A2 ?? 0;
                double mean = x;
                double variance = 0;
                bool valid = false;

                if (ArrivalDist == "exponential")
                {
                    if (x > 0)
                    {
                        valid = true;
                        mean = 1 / x;
                        variance = mean * mean;
                    }
                }
                else if (ArrivalDist == "gamma")
                {
                    mean = x * y;                         // x = K, y = theta
                    variance = x * y * y;
                    if (mean > 0 && y >= 0 && (x > 0 && y > 0))
                    {
                        valid = true;
                    }
                }
                else if (ArrivalDist == "normal")
                {
                    variance = y * y;                     // y = standard deviation
                    if (mean > 0 && y >= 0)
                    {
                        valid = true;
                    }
                }
                else
                {
                    mean = (x + y) / 2;                   // uniform
                    variance = (y - x) * (y - x) / 12;
                    if (x >= 0 && y > x)
                    {
                        valid = true;
                    }
                }

                arrivalOk = valid;
                am = mean;
                arrivalVar = variance;
            }

            // ----- Service time: mean and variance -----
            {
                double x = S1 ?? 0;
                double y = S2 ?? 0;
                double mean = x;
                double variance = 0;
                bool valid = false;

                if (ServiceDist == "exponential")
                {
                    if (x > 0)
                    {
                        valid = true;
                        mean = x;
                        variance = mean * mean;
                    }
                }
                else if (ServiceDist == "gamma")
                {
                    mean = x * y;                         // x = K, y = theta
                    variance = x * y * y;
                    if (mean > 0 && y >= 0 && (x > 0 && y > 0))
                    {
                        valid = true;
                    }
                }
                else if (ServiceDist == "normal")
                {
                    variance = y * y;                     // y = standard deviation
                    if (mean > 0 && y >= 0)
                    {
                        valid = true;
                    }
                }
                else
                {
                    mean = (x + y) / 2;                   // uniform
                    variance = (y - x) * (y - x) / 12;
                    if (x >= 0 && y > x)
                    {
                        valid = true;
                    }
                }

                serviceOk = valid;
                sm = mean;
                serviceVar = variance;
            }

            if (!arrivalOk || !serviceOk || am > 500)
            {
                ViewData["Error"] = "Enter valid positive values (uniform needs maximum greater than minimum; average arrival gap at most 500 minutes).";
                return View();
            }
            double lambda = 1 / am;
            double mu = 1 / sm;

            // ===== STEP 1: create the customers =====
            Random random = new Random();

            // M arrivals: cumulative Poisson table with mean gap = 1 / lambda, one customer per row
            bool useTable = model != "gg1" && model != "ggs";
            List<double> table = new List<double>();
            int count = Customers ?? 20;
            if (useTable)
            {
                double mean = 1 / lambda;
                double term = Math.Exp(-mean), sum = 0;
                for (int k = 0; k < 2000 && sum < 1 - 1e-10; k++)
                {
                    if (k > 0)
                    {
                        term *= mean / k;
                    }
                    sum += term;
                    table.Add(sum);
                }
                count = Math.Max(1, table.Count - 1);
            }

            // one array per column of the customer table
            double?[] gap = new double?[count];
            double[] arrival = new double[count];
            double[] service = new double[count];
            int[] level = new int[count];

            double time = 0;
            for (int i = 0; i < count; i++)
            {
                level[i] = random.Next(1, Levels + 1);
                if (i > 0)
                {
                    double g = 0;
                    if (useTable)
                    {
                        double u = random.NextDouble();
                        int row = 0;
                        while (row < table.Count && !(u <= table[row])) row++;
                        if (row == table.Count)
                        {
                            row = table.Count - 1;
                        }
                        g = row;
                    }
                    else
                    {
                        if (ArrivalDist == "exponential")
                        {
                            g = -(1 / lambda) * Math.Log(1 - random.NextDouble());
                        }
                        else if (arrivalVar <= 0)
                        {
                            g = (1 / lambda);
                        }
                        else if (ArrivalDist == "gamma")
                        {
                            // Marsaglia-Tsang method
                            double shape = (1 / lambda) * (1 / lambda) / arrivalVar;
                            double k = shape;
                            if (shape < 1)
                            {
                                k = shape + 1;
                            }
                            double d = k - 1.0 / 3, c = 1 / Math.Sqrt(9 * d);
                            double draw;
                            while (true)
                            {
                                double z = Math.Sqrt(-2 * Math.Log(1 - random.NextDouble())) * Math.Cos(2 * Math.PI * random.NextDouble());
                                double v = Math.Pow(1 + c * z, 3);
                                if (v > 0 && Math.Log(1 - random.NextDouble()) < z * z / 2 + d - d * v + d * Math.Log(v))
                                {
                                    draw = d * v;
                                    break;
                                }
                            }
                            if (shape < 1)
                            {
                                draw = draw * Math.Pow(1 - random.NextDouble(), 1 / shape);
                            }
                            g = draw * arrivalVar / (1 / lambda);
                        }
                        else if (ArrivalDist == "normal")
                        {
                            double z = Math.Sqrt(-2 * Math.Log(1 - random.NextDouble())) * Math.Cos(2 * Math.PI * random.NextDouble());
                            g = Math.Max(0, (1 / lambda) + Math.Sqrt(arrivalVar) * z);
                        }
                        else
                        {
                            double half = Math.Sqrt(3 * arrivalVar);
                            g = Math.Max(0, (1 / lambda) - half + 2 * half * random.NextDouble());
                        }
                    }
                    gap[i] = g;
                    time += g;
                }
                arrival[i] = time;

                double duration;
                {
                    if (ServiceDist == "exponential")
                    {
                        duration = -(1 / mu) * Math.Log(1 - random.NextDouble());
                    }
                    else if (serviceVar <= 0)
                    {
                        duration = (1 / mu);
                    }
                    else if (ServiceDist == "gamma")
                    {
                        // Marsaglia-Tsang method
                        double shape = (1 / mu) * (1 / mu) / serviceVar;
                        double k = shape;
                        if (shape < 1)
                        {
                            k = shape + 1;
                        }
                        double d = k - 1.0 / 3, c = 1 / Math.Sqrt(9 * d);
                        double draw;
                        while (true)
                        {
                            double z = Math.Sqrt(-2 * Math.Log(1 - random.NextDouble())) * Math.Cos(2 * Math.PI * random.NextDouble());
                            double v = Math.Pow(1 + c * z, 3);
                            if (v > 0 && Math.Log(1 - random.NextDouble()) < z * z / 2 + d - d * v + d * Math.Log(v))
                            {
                                draw = d * v;
                                break;
                            }
                        }
                        if (shape < 1)
                        {
                            draw = draw * Math.Pow(1 - random.NextDouble(), 1 / shape);
                        }
                        duration = draw * serviceVar / (1 / mu);
                    }
                    else if (ServiceDist == "normal")
                    {
                        double z = Math.Sqrt(-2 * Math.Log(1 - random.NextDouble())) * Math.Cos(2 * Math.PI * random.NextDouble());
                        duration = Math.Max(0, (1 / mu) + Math.Sqrt(serviceVar) * z);
                    }
                    else
                    {
                        double half = Math.Sqrt(3 * serviceVar);
                        duration = Math.Max(0, (1 / mu) - half + 2 * half * random.NextDouble());
                    }
                }
                // whole minutes, as in the class table
                service[i] = Math.Round(duration, MidpointRounding.AwayFromZero);
            }

            // ===== STEP 2: serve the same customers =====
            // run 0 = without priority, run 1 = with priority (only if priority was chosen)
            int runs = 1;
            if (Priority != "none")
            {
                runs = 2;
            }

            double[] totalTime = new double[runs], avgGap = new double[runs], avgService = new double[runs];
            double[] simWq = new double[runs], simW = new double[runs], simLq = new double[runs], simL = new double[runs];
            double[] utilization = new double[runs];
            int[] waited = new int[runs], maxQueue = new int[runs];

            for (int run = 0; run < runs; run++)
            {
                string rule = Priority;
                if (run == 0)
                {
                    rule = "none";
                }

                int[] priority = new int[count], server = new int[count], interrupted = new int[count];
                double[] start = new double[count], end = new double[count], wait = new double[count];
                double[] remaining = new double[count], since = new double[count];
                for (int i = 0; i < count; i++)
                {
                    if (rule != "none")
                    {
                        priority[i] = level[i];
                    }
                    remaining[i] = service[i];
                    start[i] = -1;
                }

                int[] busy = new int[servers];              // customer at each counter, -1 = free
                for (int s = 0; s < servers; s++) busy[s] = -1;
                int inService = 0;
                List<int> line = new List<int>();           // one shared waiting line
                List<(double T, int D)> changes = new List<(double T, int D)>();   // queue length changes

                // pieces of service (bars of the Gantt chart)
                List<int> segCustomer = new List<int>(), segServer = new List<int>();
                List<double> segStart = new List<double>(), segEnd = new List<double>();

                int next = 0;
                while (next < count || inService > 0)
                {
                    // next event: a counter finishes, or a customer arrives (finish first on a tie)
                    int done = -1;
                    double finish = double.MaxValue;
                    for (int s = 0; s < servers; s++)
                    {
                        if (busy[s] >= 0 && since[busy[s]] + remaining[busy[s]] < finish)
                        {
                            finish = since[busy[s]] + remaining[busy[s]];
                            done = s;
                        }
                    }

                    int counter = -1;       // counter that gets a new customer
                    int chosen = -1;        // the customer it gets
                    double now;

                    if (done >= 0 && (next >= count || finish <= arrival[next]))
                    {
                        // ----- a customer leaves -----
                        now = finish;
                        int c = busy[done];
                        end[c] = finish;
                        segCustomer.Add(c + 1);
                        segServer.Add(done + 1);
                        segStart.Add(since[c]);
                        segEnd.Add(now);
                        remaining[c] -= now - since[c];
                        since[c] = now;
                        busy[done] = -1;
                        inService--;

                        if (line.Count > 0)
                        {
                            int best = line[0];
                            foreach (int x in line)
                            {
                                if (priority[x] < priority[best] || (priority[x] == priority[best] && x < best))
                                {
                                    best = x;
                                }
                            }
                            line.Remove(best);
                            counter = done;
                            chosen = best;
                        }
                    }
                    else
                    {
                        // ----- a customer arrives -----
                        int c = next;
                        next++;
                        now = arrival[c];
                        since[c] = now;

                        int free = -1;
                        for (int s = 0; s < servers; s++)
                        {
                            if (busy[s] < 0)
                            {
                                free = s;
                                break;
                            }
                        }

                        if (free >= 0)
                        {
                            counter = free;
                            chosen = c;
                        }
                        else if (rule == "pre")
                        {
                            int low = 0;
                            for (int s = 1; s < servers; s++)
                            {
                                if (priority[busy[s]] > priority[busy[low]] ||
                                    (priority[busy[s]] == priority[busy[low]] && since[busy[s]] > since[busy[low]])) low = s;
                            }

                            if (priority[busy[low]] > priority[c])
                            {
                                int pushed = busy[low];
                                segCustomer.Add(pushed + 1);
                                segServer.Add(low + 1);
                                segStart.Add(since[pushed]);
                                segEnd.Add(now);
                                remaining[pushed] -= now - since[pushed];
                                since[pushed] = now;
                                busy[low] = -1;
                                inService--;
                                interrupted[pushed]++;
                                line.Add(pushed);
                                counter = low;
                                chosen = c;
                            }
                            else
                            {
                                line.Add(c);
                            }
                        }
                        else
                        {
                            line.Add(c);
                        }
                    }

                    // ----- start service -----
                    if (chosen >= 0)
                    {
                        if (now > since[chosen])
                        {
                            wait[chosen] += now - since[chosen];
                            changes.Add((since[chosen], 1));
                            changes.Add((now, -1));
                        }
                        if (start[chosen] < 0)
                        {
                            start[chosen] = now;
                        }
                        server[chosen] = counter + 1;
                        since[chosen] = now;
                        busy[counter] = chosen;
                        inService++;
                    }
                }

                // ----- results of this run -----
                double last = 0, work = 0, gapSum = 0, waitSum = 0, turnSum = 0;
                for (int i = 0; i < count; i++)
                {
                    if (end[i] > last)
                    {
                        last = end[i];
                    }
                    work += service[i];
                    if (i > 0)
                    {
                        gapSum += gap[i].Value;
                    }
                    waitSum += wait[i];
                    turnSum += end[i] - arrival[i];
                    if (wait[i] > 1e-9)
                    {
                        waited[run]++;
                    }
                }
                totalTime[run] = last;
                if (count > 1)
                {
                    avgGap[run] = gapSum / (count - 1);
                }
                if (last > 0)
                {
                    utilization[run] = work / (servers * last);
                }
                avgService[run] = work / count;
                simWq[run] = waitSum / count;
                simW[run] = turnSum / count;
                if (last > 0)
                {
                    simLq[run] = waitSum / last;
                    simL[run] = turnSum / last;
                }

                changes.Sort();
                List<double> stepTime = new List<double> { 0 };
                List<double> stepLength = new List<double> { 0 };
                int length = 0;
                foreach (var change in changes)
                {
                    length += change.D;
                    maxQueue[run] = Math.Max(maxQueue[run], length);
                    stepTime.Add(change.T);
                    stepLength.Add(length);
                }
                stepTime.Add(last);
                stepLength.Add(0);

                // the last run is the one shown in detail
                if (run == runs - 1)
                {
                    int[] served = new int[servers];
                    double[] busyTime = new double[servers], share = new double[servers], busyOfTime = new double[servers];
                    for (int s = 0; s < servers; s++)
                    {
                        for (int i = 0; i < segServer.Count; i++)
                        {
                            if (segServer[i] == s + 1)
                            {
                                busyTime[s] += segEnd[i] - segStart[i];
                            }
                        }
                        for (int i = 0; i < count; i++)
                        {
                            if (server[i] == s + 1)
                            {
                                served[s]++;
                            }
                        }
                        if (work > 0)
                        {
                            share[s] = busyTime[s] / work;
                        }
                        if (last > 0)
                        {
                            busyOfTime[s] = busyTime[s] / last;
                        }
                    }

                    ViewData["CustomerPriority"] = priority;
                    ViewData["CustomerServer"] = server;
                    ViewData["CustomerInterrupted"] = interrupted;
                    ViewData["CustomerStart"] = start;
                    ViewData["CustomerEnd"] = end;
                    ViewData["CustomerWait"] = wait;
                    ViewData["SegCustomer"] = segCustomer;
                    ViewData["SegServer"] = segServer;
                    ViewData["SegStart"] = segStart;
                    ViewData["SegEnd"] = segEnd;
                    ViewData["StepTime"] = stepTime;
                    ViewData["StepLength"] = stepLength;
                    ViewData["Served"] = served;
                    ViewData["BusyTime"] = busyTime;
                    ViewData["Share"] = share;
                    ViewData["BusyOfTime"] = busyOfTime;
                }
            }

            // ----- formulas -----
            double ca2 = arrivalVar * lambda * lambda;
            double cs2 = serviceVar * mu * mu;
            bool stable = false;
            string message = null;
            double rho = 0, l = 0, lq = 0, w = 0, wq = 0;
            double? p0 = null, probWait = null;

            if (lambda <= 0 || mu <= 0 || servers < 1)
            {
                message = "Lambda, Mu and number of servers must be greater than 0.";
            }
            else
            {
                rho = lambda / (servers * mu);

                if (rho >= 1)
                {
                    message = "System is not stable (rho >= 1). Arrivals are faster than the servers can handle.";
                }
                else if (model == "mm1")
                {
                    stable = true;
                    p0 = 1 - rho;
                    probWait = rho;
                    l = rho / (1 - rho);
                    lq = rho * rho / (1 - rho);
                    w = 1 / (mu - lambda);
                    wq = rho / (mu - lambda);
                }
                else if (model == "mms")
                {
                    stable = true;

                    // Erlang C  (a = lambda / mu)
                    double a = lambda / mu;
                    double sum = 0;
                    double term = 1;
                    for (int k = 0; k < servers; k++)      // sum of a^k / k!  for k = 0 .. c-1
                    {
                        sum = sum + term;
                        term = term * a / (k + 1);
                    }
                    double last = 1;
                    for (int k = 1; k <= servers; k++)     // a^c / c!
                    {
                        last = last * a / k;
                    }
                    last = last / (1 - a / servers);

                    p0 = 1 / (sum + last);
                    probWait = last / (sum + last);
                    double wqMMc = probWait.Value / (servers * mu - lambda);

                    wq = wqMMc;

                    w = wq + 1 / mu;
                    lq = lambda * wq;
                    l = lambda * w;

                }
                else if (model == "mg1")
                {
                    // Pollaczek-Khinchine
                    stable = true;
                    p0 = 1 - rho;
                    probWait = rho;
                    double variance = cs2 / (mu * mu);
                    double queue = (lambda * lambda * variance + rho * rho) / (2 * (1 - rho));
                    wq = queue / lambda;

                    w = wq + 1 / mu;
                    lq = lambda * wq;
                    l = lambda * w;

                }
                else if (model == "gg1")
                {
                    // Marchal (approximation)
                    stable = true;
                    p0 = 1 - rho;
                    probWait = rho;
                    wq = rho * rho * (1 + cs2) * (ca2 + rho * rho * cs2)
                        / (2 * (1 - rho) * (1 + rho * rho * cs2)) / lambda;

                    w = wq + 1 / mu;
                    lq = lambda * wq;
                    l = lambda * w;

                }
                else if (model == "ggs")
                {
                    // Allen-Cunneen (approximation)
                    stable = true;

                    // Erlang C  (a = lambda / mu)
                    double a = lambda / mu;
                    double sum = 0;
                    double term = 1;
                    for (int k = 0; k < servers; k++)      // sum of a^k / k!  for k = 0 .. c-1
                    {
                        sum = sum + term;
                        term = term * a / (k + 1);
                    }
                    double last = 1;
                    for (int k = 1; k <= servers; k++)     // a^c / c!
                    {
                        last = last * a / k;
                    }
                    last = last / (1 - a / servers);

                    p0 = 1 / (sum + last);
                    probWait = last / (sum + last);
                    double wqMMc = probWait.Value / (servers * mu - lambda);

                    wq = wqMMc * (ca2 + cs2) / 2;

                    w = wq + 1 / mu;
                    lq = lambda * wq;
                    l = lambda * w;

                }
                else if (model == "mgs")
                {
                    // Allen-Cunneen with Ca2 = 1 (approximation)
                    stable = true;

                    // Erlang C  (a = lambda / mu)
                    double a = lambda / mu;
                    double sum = 0;
                    double term = 1;
                    for (int k = 0; k < servers; k++)      // sum of a^k / k!  for k = 0 .. c-1
                    {
                        sum = sum + term;
                        term = term * a / (k + 1);
                    }
                    double last = 1;
                    for (int k = 1; k <= servers; k++)     // a^c / c!
                    {
                        last = last * a / k;
                    }
                    last = last / (1 - a / servers);

                    p0 = 1 / (sum + last);
                    probWait = last / (sum + last);
                    double wqMMc = probWait.Value / (servers * mu - lambda);

                    wq = wqMMc * (1 + cs2) / 2;

                    w = wq + 1 / mu;
                    lq = lambda * wq;
                    l = lambda * w;

                }
            }

            ViewData["Stable"] = stable;
            ViewData["Message"] = message;
            ViewData["Rho"] = rho;
            ViewData["L"] = l;
            ViewData["Lq"] = lq;
            ViewData["W"] = w;
            ViewData["Wq"] = wq;

            ViewData["HasResult"] = true;
            ViewData["Count"] = count;
            ViewData["Gap"] = gap;
            ViewData["Arrival"] = arrival;
            ViewData["Service"] = service;
            ViewData["TotalTime"] = totalTime;
            ViewData["AvgGap"] = avgGap;
            ViewData["AvgService"] = avgService;
            ViewData["SimWq"] = simWq;
            ViewData["SimW"] = simW;
            ViewData["SimLq"] = simLq;
            ViewData["SimL"] = simL;
            ViewData["Utilization"] = utilization;
            ViewData["Waited"] = waited;
            ViewData["MaxQueue"] = maxQueue;
            return View();
        }
    }
}
