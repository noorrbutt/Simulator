using QueuingModelSimulator.Models;

namespace QueuingModelSimulator.Services.QueueModels
{
    // M/G/1 : exponential arrivals, ANY service distribution, 1 server
    // Uses the Pollaczek-Khinchine formula (EXACT)
    public class MG1Model : QueueModelBase
    {
        protected override void Solve(QueueParameters p, QueueModelResult r)
        {
            // Variance of service time (in hours squared) = Cs2 / mu^2
            double variance = p.Cs2 / (p.Mu * p.Mu);

            r.P0 = 1 - r.Rho;
            r.ProbWait = r.Rho;

            // Lq = (lambda^2 * variance + rho^2) / (2 * (1 - rho))
            double lq = (p.Lambda * p.Lambda * variance + r.Rho * r.Rho) / (2 * (1 - r.Rho));
            double wqHours = lq / p.Lambda;

            FillFromWq(p, r, wqHours);
        }
    }
}
