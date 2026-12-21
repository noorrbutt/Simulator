using QueuingModelSimulator.Models;

namespace QueuingModelSimulator.Services.QueueModels
{
    // Every model class has the same method
    public interface IQueueModel
    {
        QueueModelResult Calculate(QueueParameters p);
    }
}
