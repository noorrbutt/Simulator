using QueuingModelSimulator.Models;

namespace QueuingModelSimulator.Services.QueueModels
{
    // Common work for all models: copy inputs, check rho < 1, then call the model's own formulas
    public abstract class QueueModelBase : IQueueModel
    {
        public QueueModelResult Calculate(QueueParameters p)
        {
            QueueModelResult r = new QueueModelResult();
            r.Lambda = p.Lambda;
            r.Mu = p.Mu;
            r.Servers = p.Servers;
            r.Ca2 = p.Ca2;
            r.Cs2 = p.Cs2;

            if (p.Lambda <= 0 || p.Mu <= 0 || p.Servers < 1)
            {
                r.IsStable = false;
                r.Message = "Lambda, Mu and number of servers must be greater than 0.";
                return r;
            }

            // rho = lambda / (S * mu)
            r.Rho = p.Lambda / (p.Servers * p.Mu);

            // The queue only works if rho < 1, else it grows forever
            if (r.Rho >= 1)
            {
                r.IsStable = false;
                r.Message = "System is not stable (rho >= 1). Arrivals are faster than the servers can handle.";
                return r;
            }

            r.IsStable = true;
            Solve(p, r);   // each model fills in the rest
            return r;
        }

        // Each model writes its own formulas here
        protected abstract void Solve(QueueParameters p, QueueModelResult r);

        // Once Wq (in HOURS) is known, the rest follows from Little's law
        protected void FillFromWq(QueueParameters p, QueueModelResult r, double wqHours)
        {
            double wHours = wqHours + 1 / p.Mu;   // all in minutes   // W = Wq + service time
            r.Wq = wqHours;                  // convert to minutes
            r.W = wHours;
            r.Lq = p.Lambda * wqHours;            // Lq = lambda * Wq
            r.L = p.Lambda * wHours;              // L  = lambda * W
        }
    }
}
