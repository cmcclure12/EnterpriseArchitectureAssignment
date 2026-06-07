namespace GLMS_Backend.Observers
{
    public interface IContractNotifier
    {
        void RegisterObserver(IContractObserver observer);
        Task NotifyObserverAsync(int contractId, string newStatus);
    }
}
