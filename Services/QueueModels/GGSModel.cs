using QueuingModelSimulator.Models;

namespace QueuingModelSimulator.Services.QueueModels
{
    // G/G/S : ANY arrivals, ANY service, S servers
    // Uses the Allen-Cunneen formula (APPROXIMATION)
    public class GGSModel : QueueModelBase
    {
        protected override void Solve(QueueParameters p, QueueModelResult r)
        {
            double a = p.Lambda / p.Mu;
            r.ProbWait = ErlangC.ProbWait(p.Servers, a);

            // Start from the M/M/S wait, then correct it for the real distributions
            // Wq = Wq(M/M/S) * (Ca2 + Cs2) / 2
            double wqHours = ErlangC.WqMMS(p.Servers, p.Lambda, p.Mu) * (p.Ca2 + p.Cs2) / 2;

            r.P0 = ErlangC.P0(p.Servers, p.Lambda / p.Mu);
            FillFromWq(p, r, wqHours);
        }
    }
}
