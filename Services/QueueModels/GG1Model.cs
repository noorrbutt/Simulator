using QueuingModelSimulator.Models;

namespace QueuingModelSimulator.Services.QueueModels
{
    // G/G/1 : ANY arrival distribution, ANY service distribution, 1 server
    // Uses Kingman's formula (APPROXIMATION)
    public class GG1Model : QueueModelBase
    {
        protected override void Solve(QueueParameters p, QueueModelResult r)
        {
            r.P0 = 1 - r.Rho;
            r.ProbWait = r.Rho;

            // Wq = (rho / (1 - rho)) * ((Ca2 + Cs2) / 2) * (1 / mu)
            double wqHours = r.Rho * r.Rho * (1 + p.Cs2) * (p.Ca2 + r.Rho * r.Rho * p.Cs2)
                / (2 * (1 - r.Rho) * (1 + r.Rho * r.Rho * p.Cs2)) / p.Lambda;   // Marchal

            FillFromWq(p, r, wqHours);
        }
    }
}
