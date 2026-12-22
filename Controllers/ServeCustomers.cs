using Microsoft.AspNetCore.Mvc;

namespace QueuingModelSimulator.Controllers
{
    // STEP 2 of the simulator: the event loop (who arrives, who leaves, who is served next).
    public partial class QueueController : Controller
    {
        private void ServeCustomers(string Priority, int servers,
            double?[] gap, double[] arrival, double[] service, int[] level)
        {
            int count = arrival.Length;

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

                // ----- results of this run (see RunResults.cs) -----
                double last, work;
                List<double> stepTime, stepLength;
                RunResults(run, servers, gap, arrival, service, end, wait, changes,
                    totalTime, avgGap, avgService, simWq, simW, simLq, simL, utilization, waited, maxQueue,
                    out last, out work, out stepTime, out stepLength);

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
        }
    }
}
