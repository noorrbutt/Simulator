using Microsoft.AspNetCore.Mvc;

namespace QueuingModelSimulator.Controllers
{
    // Totals and averages of one simulation run.
    public partial class QueueController : Controller
    {
        private static void RunResults(int run, int servers,
            double?[] gap, double[] arrival, double[] service, double[] end, double[] wait,
            List<(double T, int D)> changes,
            double[] totalTime, double[] avgGap, double[] avgService, double[] simWq, double[] simW,
            double[] simLq, double[] simL, double[] utilization, int[] waited, int[] maxQueue,
            out double last, out double work, out List<double> stepTime, out List<double> stepLength)
        {
            int count = arrival.Length;
            last = 0;
            work = 0;
            double gapSum = 0, waitSum = 0, turnSum = 0;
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
            stepTime = new List<double> { 0 };
            stepLength = new List<double> { 0 };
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
        }
    }
}
