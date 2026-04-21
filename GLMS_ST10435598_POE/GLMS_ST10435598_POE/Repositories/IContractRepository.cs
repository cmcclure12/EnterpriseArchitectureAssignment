using GLMS_ST10435598_POE.Models;

namespace GLMS_ST10435598_POE.Repositories
{
    public interface IContractRepository
    {
        Task<List<Contract>> GetAllContractsAsync();
        Task<Contract> GetContractByIdAsync(int contractId);
        Task<List<Contract>> GetContractsByDateAsync(DateOnly? startDate, DateOnly? endDate);
        Task<List<Contract>> GetContractsByStatusAsync(string? status);
        Task<List<Contract>> GetContractsByFilterAsync(DateOnly? startDate, DateOnly? endDate, string? status);
        Task InsertContractAsync(Contract contract);
        Task DeleteContractAsync(int contractId);
        Task UpdateContractAsync(Contract contract);
        Task<bool> ContractExistsAsync(int contractId);
        Task UpdateStatusAsync(int id, string newStatus);
        Task<List<Contract>> GetContractsByClientIdAsync(int clientId);

    }
}
