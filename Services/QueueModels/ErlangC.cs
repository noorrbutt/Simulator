namespace QueuingModelSimulator.Services.QueueModels
{
    // Helper maths for models with S servers
    // a = lambda / mu   (called "offered load")
    public static class ErlangC
    {
        // Part of the P0 formula: sum of a^k / k!  for k = 0 .. S-1
        private static double SumBelowS(int servers, double a)
        {
            double sum = 0;
            double term = 1;                  // a^0 / 0!
            for (int k = 0; k < servers; k++)
            {
                sum = sum + term;
                term = term * a / (k + 1);    // next term: a^(k+1) / (k+1)!
            }
            return sum;
        }

        // a^S / S!  / (1 - rho)
        private static double LastTerm(int servers, double a)
        {
            double term = 1;
            for (int k = 1; k <= servers; k++)
            {
                term = term * a / k;          // builds a^S / S!
            }
            double rho = a / servers;
            return term / (1 - rho);
        }

        // P0 = probability that the system is empty
        public static double P0(int servers, double a)
        {
            return 1 / (SumBelowS(servers, a) + LastTerm(servers, a));
        }

        // Erlang C = probability that an arriving customer has to wait
        public static double ProbWait(int servers, double a)
        {
            double last = LastTerm(servers, a);
            return last / (SumBelowS(servers, a) + last);
        }

        // Average wait in queue (minutes) for M/M/S
        public static double WqMMS(int servers, double lambda, double mu)
        {
            double a = lambda / mu;
            double c = ProbWait(servers, a);
            return c / (servers * mu - lambda);
        }
    }
}
