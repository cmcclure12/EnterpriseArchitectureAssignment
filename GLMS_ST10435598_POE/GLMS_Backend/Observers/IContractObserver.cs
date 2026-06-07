namespace GLMS_Backend.Observers
{
    public interface IContractObserver
    {
        Task UpdateInContractStatusAsync(int contractId, string newStatus);
    }
}
