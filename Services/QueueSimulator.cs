using QueuingModelSimulator.Models;

namespace QueuingModelSimulator.Services
{
    // One engine used by all six simulators. Step 1 creates the customers,
    // step 2 serves them (so "with" and "without" priority use the same customers).
    public class QueueSimulator
    {
        public List<SimCustomer> Create(SimInput input, QueueModelInfo model, QueueParameters p, Random random)
        {
            // Class method (M arrivals): Poisson table with mean gap = 1 / lambda, one customer per row
            var table = model.ArrivalGeneral ? null : PoissonTable(1 / p.Lambda);
            int count = table != null ? Math.Max(1, table.Count - 1) : input.Customers ?? 20;
            var list = new List<SimCustomer>();
            double time = 0;

            for (int i = 0; i < count; i++)
            {
                var c = new SimCustomer { Number = i + 1, Priority = random.Next(1, input.Levels + 1) };
                if (i > 0)
                {
                    if (table != null)
                    {
                        double u = random.NextDouble();
                        int gap = table.FindIndex(x => u <= x);
                        c.Gap = gap < 0 ? table.Count - 1 : gap;
                    }
                    else                          // G arrivals: chosen distribution
                        c.Gap = DistributionHelper.NextTime(random, p.ArrivalDist, 1 / p.Lambda, p.ArrivalVar);
                    time += c.Gap.Value;
                }
                c.Arrival = time;
                // whole minutes, as in the class table
                c.Service = Math.Round(DistributionHelper.NextTime(random, p.ServiceDist, 1 / p.Mu, p.ServiceVar),
                    MidpointRounding.AwayFromZero);
                list.Add(c);
            }
            return list;
        }

        static List<double> PoissonTable(double mean)
        {
            double term = Math.Exp(-mean), sum = 0;
            var table = new List<double>();
            for (int k = 0; k < 2000 && sum < 1 - 1e-10; k++)
            {
                if (k > 0) term *= mean / k;
                sum += term;
                table.Add(sum);
            }
            return table;
        }

        // priority: none = first come first served, nonpre = next free counter takes the
        // highest priority, pre = a higher priority also interrupts a lower one
        public SimulationResult Serve(List<SimCustomer> source, int servers, string priority)
        {
            var all = source.Select(c => new SimCustomer
            {
                Number = c.Number, Arrival = c.Arrival, Service = c.Service, Gap = c.Gap,
                Priority = priority == "none" ? 0 : c.Priority, Remaining = c.Service, Start = -1
            }).ToList();

            var r = new SimulationResult { Customers = all };
            var busy = new SimCustomer[servers];
            var line = new List<SimCustomer>();       // one shared waiting line
            var changes = new List<(double T, int D)>();   // queue length changes
            int next = 0;

            void Begin(int s, SimCustomer c, double now)
            {
                if (now > c.Since)
                {
                    c.Wait += now - c.Since;
                    changes.Add((c.Since, 1));
                    changes.Add((now, -1));
                }
                if (c.Start < 0) c.Start = now;
                c.Server = s + 1;
                c.Since = now;
                busy[s] = c;
            }

            void Stop(int s, double now)
            {
                var c = busy[s];
                r.Segments.Add(new Segment(c.Number, s + 1, c.Since, now));
                c.Remaining -= now - c.Since;
                c.Since = now;
                busy[s] = null;
            }

            while (next < all.Count || busy.Any(x => x != null))
            {
                // Next event: a counter finishes, or a customer arrives (finish first on a tie)
                int done = -1;
                double finish = double.MaxValue;
                for (int s = 0; s < servers; s++)
                    if (busy[s] != null && busy[s].Since + busy[s].Remaining < finish)
                    { finish = busy[s].Since + busy[s].Remaining; done = s; }

                if (done >= 0 && (next >= all.Count || finish <= all[next].Arrival))
                {
                    busy[done].End = finish;
                    Stop(done, finish);
                    if (line.Count > 0)
                    {
                        var c = line.OrderBy(x => x.Priority).ThenBy(x => x.Number).First();
                        line.Remove(c);
                        Begin(done, c, finish);
                    }
                    continue;
                }

                var cust = all[next++];
                double now = cust.Arrival;
                cust.Since = now;

                int free = Enumerable.Range(0, servers).Where(s => busy[s] == null).DefaultIfEmpty(-1).First();
                if (free >= 0) { Begin(free, cust, now); continue; }

                if (priority == "pre")
                {
                    int low = Enumerable.Range(0, servers)
                        .OrderByDescending(s => busy[s].Priority).ThenByDescending(s => busy[s].Since).First();
                    if (busy[low].Priority > cust.Priority)
                    {
                        var pushed = busy[low];
                        Stop(low, now);
                        pushed.Interrupted++;
                        line.Add(pushed);
                        Begin(low, cust, now);
                        continue;
                    }
                }
                line.Add(cust);
            }

            double end = all.Max(x => x.End), work = all.Sum(x => x.Service);
            r.TotalTime = end;
            r.AvgInterArrival = all.Where(x => x.Gap.HasValue).Select(x => x.Gap.Value).DefaultIfEmpty(0).Average();
            r.Utilization = end > 0 ? work / (servers * end) : 0;
            r.AvgService = all.Average(x => x.Service);
            r.Wq = all.Average(x => x.Wait);
            r.W = all.Average(x => x.Turnaround);
            r.Lq = end > 0 ? all.Sum(x => x.Wait) / end : 0;
            r.L = end > 0 ? all.Sum(x => x.Turnaround) / end : 0;
            r.Waited = all.Count(x => x.Wait > 1e-9);

            for (int s = 1; s <= servers; s++)
            {
                double b = r.Segments.Where(x => x.Server == s).Sum(x => x.End - x.Start);
                r.Counters.Add(new CounterStat { Number = s, Served = all.Count(x => x.Server == s), Busy = b,
                    Share = work > 0 ? b / work : 0, BusyOfTime = end > 0 ? b / end : 0 });
            }

            int level = 0;
            r.QueueSteps.Add(new[] { 0.0, 0.0 });
            foreach (var e in changes.OrderBy(x => x.T).ThenBy(x => x.D))
            {
                level += e.D;
                r.MaxQueue = Math.Max(r.MaxQueue, level);
                r.QueueSteps.Add(new[] { e.T, (double)level });
            }
            r.QueueSteps.Add(new[] { end, 0.0 });
            return r;
        }
    }
}
