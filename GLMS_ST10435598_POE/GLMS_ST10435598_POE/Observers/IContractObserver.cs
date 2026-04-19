namespace GLMS_ST10435598_POE.Observers
{
    public interface IContractObserver
    {
        Task UpdateInContractStatusAsync(int contractId, string newStatus);
    }
}
