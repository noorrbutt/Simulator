using QueuingModelSimulator.Models;

namespace QueuingModelSimulator.Services
{
    // Every counter has its own line. A customer joins the shortest one.
    public class QueueSimulator
    {
        public SimulationResult Run(SimInput input, Random random,
            List<(string Date, double Arrival, double? Service, double? Wait)> records)
        {
            var r = new SimulationResult();
            int c = input.Servers;

            // Cumulative Poisson table of the mean inter-arrival time (1 / lambda)
            double mean = 1 / input.Lambda, term = Math.Exp(-mean), sum = 0;
            var table = new List<double>();
            for (int k = 0; k < 2000 && sum < 1 - 1e-10; k++)
            {
                if (k > 0) term *= mean / k;
                sum += term;
                table.Add(sum);
            }

            double time = 0;
            double[] freeAt = new double[c];
            int[] longest = new int[c];
            bool csv = input.Source == "csv";
            double average = csv ? records.Where(x => x.Service.HasValue).Average(x => x.Service.Value) : 0;
            int count = csv ? Math.Min(input.Customers ?? records.Count, records.Count) : input.Customers ?? 20;
            double offset = 0, dayStart = 0;

            for (int i = 1; i <= count; i++)
            {
                double? gapTime = null;
                if (csv)
                {
                    var rec = records[i - 1];
                    bool newDay = i == 1 || rec.Date != records[i - 2].Date;
                    if (newDay)   // each day starts after the previous one has finished
                    {
                        offset = r.Customers.Count == 0 ? 0 : r.Customers.Max(x => x.End);
                        dayStart = rec.Arrival;
                    }
                    else gapTime = rec.Arrival - records[i - 2].Arrival;
                    time = offset + rec.Arrival - dayStart;
                }
                else if (i > 1)
                {
                    double u = random.NextDouble();
                    int gap = table.FindIndex(x => u <= x);
                    gapTime = gap < 0 ? table.Count - 1 : gap;
                    time += gapTime.Value;
                }

                // Shortest line (waiting + being served); ties go to the lowest number
                int best = 0, fewest = int.MaxValue;
                for (int s = 0; s < c; s++)
                {
                    int inLine = r.Customers.Count(x => x.Server == s + 1 && x.End > time);
                    if (inLine < fewest) { fewest = inLine; best = s; }
                }

                var cust = new SimCustomer
                {
                    Number = i,
                    Server = best + 1,
                    Arrival = time,
                    Start = Math.Max(time, freeAt[best]),
                    Gap = gapTime,
                    Service = csv ? records[i - 1].Service ?? average : -input.MeanService * Math.Log(1 - random.NextDouble()),
                    Estimated = csv && !records[i - 1].Service.HasValue,
                    RecordedWait = csv ? records[i - 1].Wait : null
                };
                freeAt[best] = cust.End;
                r.Customers.Add(cust);

                int waiting = r.Customers.Count(x => x.Server == best + 1 && x.Start > time);
                longest[best] = Math.Max(longest[best], waiting);
            }

            var all = r.Customers;
            double end = all.Max(x => x.End), busy = all.Sum(x => x.Service);
            r.TotalTime = end;
            r.AvgInterArrival = all.Where(x => x.Gap.HasValue).Select(x => x.Gap.Value).DefaultIfEmpty(0).Average();
            r.Utilization = busy / (c * end);
            r.AvgService = all.Average(x => x.Service);
            r.Wq = all.Average(x => x.Wait);
            r.W = all.Average(x => x.Turnaround);
            r.Lq = all.Sum(x => x.Wait) / end;
            r.L = all.Sum(x => x.Turnaround) / end;
            r.Waited = all.Count(x => x.Wait > 0);

            for (int s = 1; s <= c; s++)
            {
                var mine = all.Where(x => x.Server == s).ToList();
                double b = mine.Sum(x => x.Service);
                r.Counters.Add(new CounterStat { Number = s, Served = mine.Count, Busy = b,
                    Share = b / busy, BusyOfTime = b / end, LongestLine = longest[s - 1] });
            }

            // +1 when a customer starts waiting, -1 when service starts
            int level = 0;
            r.QueueSteps.Add(new[] { 0.0, 0.0 });
            foreach (var e in all.Where(x => x.Wait > 0)
                .SelectMany(x => new[] { (T: x.Arrival, D: 1), (T: x.Start, D: -1) })
                .OrderBy(x => x.T).ThenBy(x => x.D))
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