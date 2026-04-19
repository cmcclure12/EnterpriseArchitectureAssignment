namespace GLMS_ST10435598_POE.Observers
{
    public interface IContractNotifier
    {
        void RegisterObserver(IContractObserver observer);
        Task NotifyObserverAsync(int contractId, string newStatus);
    }
}
