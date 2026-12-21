using QueuingModelSimulator.Models;
using QueuingModelSimulator.Services.QueueModels;

namespace QueuingModelSimulator.Services
{
    // The list of all six models. Pages and controllers ask this class for a model by its key.
    public class QueueCatalog
    {
        public List<QueueModelInfo> Models { get; private set; } = new List<QueueModelInfo>();

        public QueueCatalog()
        {
            Models.Add(new QueueModelInfo
            {
                Key = "mm1", Name = "M/M/1",
                Description = "Exponential arrivals, exponential service, 1 counter.",
                FormulaText = "rho = lambda/mu;  L = rho/(1-rho);  Lq = rho^2/(1-rho);  W = 1/(mu-lambda);  Wq = rho/(mu-lambda)",
                ArrivalGeneral = false, ServiceGeneral = false, MultiServer = false, IsExact = true,
                Calculator = new MM1Model()
            });

            Models.Add(new QueueModelInfo
            {
                Key = "mms", Name = "M/M/c",
                Description = "Exponential arrivals, exponential service, c counters.",
                FormulaText = "rho = lambda/(c*mu);  Erlang C = P(customer waits);  Lq = ErlangC * rho/(1-rho);  Wq = Lq/lambda;  W = Wq + 1/mu",
                ArrivalGeneral = false, ServiceGeneral = false, MultiServer = true, IsExact = true,
                Calculator = new MMSModel()
            });

            Models.Add(new QueueModelInfo
            {
                Key = "mg1", Name = "M/G/1",
                Description = "Exponential arrivals, general service (exponential, gamma, normal, uniform), 1 counter.",
                FormulaText = "Pollaczek-Khinchine:  Lq = (lambda^2 * variance + rho^2) / (2(1-rho));  Wq = Lq/lambda;  W = Wq + 1/mu",
                ArrivalGeneral = false, ServiceGeneral = true, MultiServer = false, IsExact = true,
                Calculator = new MG1Model()
            });

            Models.Add(new QueueModelInfo
            {
                Key = "gg1", Name = "G/G/1",
                Description = "General arrivals, general service (exponential, gamma, normal, uniform), 1 counter.",
                FormulaText = "Marchal:  Lq = rho^2 (1+Cs2)(Ca2+rho^2 Cs2) / (2(1-rho)(1+rho^2 Cs2));  Wq = Lq/lambda;  W = Wq + 1/mu",
                ArrivalGeneral = true, ServiceGeneral = true, MultiServer = false, IsExact = false,
                Calculator = new GG1Model()
            });

            Models.Add(new QueueModelInfo
            {
                Key = "ggs", Name = "G/G/c",
                Description = "General arrivals, general service (exponential, gamma, normal, uniform), c counters.",
                FormulaText = "Allen-Cunneen:  Wq = Wq(M/M/c) * (Ca2+Cs2)/2;  Lq = lambda*Wq;  W = Wq + 1/mu",
                ArrivalGeneral = true, ServiceGeneral = true, MultiServer = true, IsExact = false,
                Calculator = new GGSModel()
            });

            Models.Add(new QueueModelInfo
            {
                Key = "mgs", Name = "M/G/c",
                Description = "Exponential arrivals, general service (exponential, gamma, normal, uniform), c counters.",
                FormulaText = "Allen-Cunneen with Ca2 = 1:  Wq = Wq(M/M/c) * (1+Cs2)/2;  Lq = lambda*Wq;  W = Wq + 1/mu",
                ArrivalGeneral = false, ServiceGeneral = true, MultiServer = true, IsExact = false,
                Calculator = new MGSModel()
            });
        }

        public QueueModelInfo Find(string key)
        {
            foreach (QueueModelInfo m in Models)
            {
                if (m.Key == key) return m;
            }
            return null;
        }
    }
}
