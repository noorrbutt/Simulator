using QueuingModelSimulator.Models;

namespace QueuingModelSimulator.Services.QueueModels
{
    // M/G/S : exponential arrivals, ANY service, S servers
    // Same Allen-Cunneen idea as G/G/S but arrivals are exponential, so Ca2 = 1 (APPROXIMATION)
    public class MGSModel : QueueModelBase
    {
        protected override void Solve(QueueParameters p, QueueModelResult r)
        {
            double a = p.Lambda / p.Mu;
            r.ProbWait = ErlangC.ProbWait(p.Servers, a);

            // Wq = Wq(M/M/S) * (1 + Cs2) / 2
            double wqHours = ErlangC.WqMMS(p.Servers, p.Lambda, p.Mu) * (1 + p.Cs2) / 2;

            r.P0 = ErlangC.P0(p.Servers, p.Lambda / p.Mu);
            FillFromWq(p, r, wqHours);
        }
    }
}
