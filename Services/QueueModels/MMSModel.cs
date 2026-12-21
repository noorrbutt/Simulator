using QueuingModelSimulator.Models;

namespace QueuingModelSimulator.Services.QueueModels
{
    // M/M/S : exponential arrivals, exponential service, S servers (EXACT, Erlang C)
    public class MMSModel : QueueModelBase
    {
        protected override void Solve(QueueParameters p, QueueModelResult r)
        {
            double a = p.Lambda / p.Mu;   // offered load

            r.P0 = ErlangC.P0(p.Servers, a);
            r.ProbWait = ErlangC.ProbWait(p.Servers, a);

            double wqHours = ErlangC.WqMMS(p.Servers, p.Lambda, p.Mu);
            FillFromWq(p, r, wqHours);

            // P(n): up to S customers each has his own server, after that they queue
            double pn = r.P0.Value;
            r.Pn.Add(pn);
            for (int n = 1; n <= 10; n++)
            {
                if (n <= p.Servers)
                    pn = pn * a / n;
                else
                    pn = pn * a / p.Servers;
                r.Pn.Add(pn);
            }
        }
    }
}
