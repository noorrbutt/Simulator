using QueuingModelSimulator.Models;

namespace QueuingModelSimulator.Services.QueueModels
{
    // M/M/1 : exponential arrivals, exponential service, 1 server (EXACT formulas)
    public class MM1Model : QueueModelBase
    {
        protected override void Solve(QueueParameters p, QueueModelResult r)
        {
            r.P0 = 1 - r.Rho;                           // P0 = 1 - rho
            r.ProbWait = r.Rho;                         // a customer waits if the server is busy
            r.L = r.Rho / (1 - r.Rho);                  // L  = rho / (1 - rho)
            r.Lq = r.Rho * r.Rho / (1 - r.Rho);         // Lq = rho^2 / (1 - rho)
            r.W = 1 / (p.Mu - p.Lambda);           // W  = 1 / (mu - lambda)   (minutes)
            r.Wq = r.Rho / (p.Mu - p.Lambda);      // Wq = rho / (mu - lambda) (minutes)

            // P(n) = (1 - rho) * rho^n
            for (int n = 0; n <= 10; n++)
            {
                r.Pn.Add((1 - r.Rho) * Math.Pow(r.Rho, n));
            }
        }
    }
}
