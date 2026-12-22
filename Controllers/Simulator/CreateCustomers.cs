using Microsoft.AspNetCore.Mvc;

namespace QueuingModelSimulator.Controllers
{
    // STEP 1 of the simulator: arrival and service time of every customer.
    public partial class QueueController : Controller
    {
        private static void CreateCustomers(int? Customers, int Levels, bool useTable,
            string ArrivalDist, string ServiceDist, double lambda, double mu,
            double arrivalVar, double serviceVar,
            out double?[] gap, out double[] arrival, out double[] service, out int[] level)
        {
            Random random = new Random();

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
            gap = new double?[count];
            arrival = new double[count];
            service = new double[count];
            level = new int[count];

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
                        g = RandomTime(ArrivalDist, lambda, arrivalVar, random);
                    }
                    gap[i] = g;
                    time += g;
                }
                arrival[i] = time;

                double duration = RandomTime(ServiceDist, mu, serviceVar, random);
                // whole minutes, as in the class table
                service[i] = Math.Round(duration, MidpointRounding.AwayFromZero);
            }
        }
    }
}
