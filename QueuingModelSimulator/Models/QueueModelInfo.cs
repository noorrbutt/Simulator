using QueuingModelSimulator.Services.QueueModels;

namespace QueuingModelSimulator.Models
{
    // Describes one of the six queuing models (name, what it allows, formulas)
    public class QueueModelInfo
    {
        public string Key { get; set; }            // used in the URL: mm1, mms, ...
        public string Name { get; set; }           // M/M/1
        public string Description { get; set; }
        public string FormulaText { get; set; }

        public bool ArrivalGeneral { get; set; }   // true = user can choose uniform/exponential arrivals
        public bool ServiceGeneral { get; set; }   // true = user can choose uniform/exponential service
        public bool MultiServer { get; set; }      // true = more than one counter
        public bool IsExact { get; set; }          // false = formulas are only an approximation

        public IQueueModel Calculator { get; set; }
    }
}
