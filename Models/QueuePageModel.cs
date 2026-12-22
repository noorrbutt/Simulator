namespace QueuingModelSimulator.Models
{
    public class QueuePageModel
    {
        public QueueInput Input { get; set; } = new QueueInput();
        public QueueModelResult Result { get; set; }
    }

    public class SimPageModel
    {
        public SimInput Input { get; set; } = new SimInput();
        public SimulationResult Result { get; set; }
        public SimulationResult Plain { get; set; }        // same customers, no priority
        public QueueModelResult Formula { get; set; }      // the model's own answer
        public string Error { get; set; }
    }
}
