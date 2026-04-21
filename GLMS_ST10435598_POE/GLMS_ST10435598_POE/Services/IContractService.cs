using GLMS_ST10435598_POE.Models;
using Microsoft.AspNetCore.Components.Forms;

namespace GLMS_ST10435598_POE.Services
{
    public interface IContractService
    {
        Task<List<Contract>> GetAllContractsAsync();
        Task<Contract> GetContractByContractIdAsync(int contractId);
        Task<List<Contract>>GetContractsByFilterAsync(DateOnly? startDate, DateOnly? endDate, string? status);
        Task<List<Contract>>GetActiveContractsAsync();
        Task<List<Contract>> GetContractByClientIdAsync(int clientId);
        Task InsertContractAsync(int clientId, DateOnly startDate, DateOnly endDate, string serviceLevel, IBrowserFile contractPdf);
        Task DeleteContractAsync(int contractId);
        Task UpdateContractStatusAsync(int contractId, string newStatus);
        Task UpdateContractAsync(int contractId, int clientId, DateOnly startDate, DateOnly endDate, string serviceLevel);


    }
}
