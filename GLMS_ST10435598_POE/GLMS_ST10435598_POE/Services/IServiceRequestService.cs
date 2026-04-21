using GLMS_ST10435598_POE.Models;

namespace GLMS_ST10435598_POE.Services
{
    public interface IServiceRequestService
    {
        Task<List<ServiceRequest>> GetAllServiceRequestsAsync();
        Task<ServiceRequest?> GetServiceRequestByIdAsync(int serviceRequestId);
        Task<List<ServiceRequest>> GetServiceRequestByContractIdAsync(int contractId);
        Task InsertServiceRequestAsync(int contractId, string description, decimal usdCost, string status);
        Task UpdateServiceRequestAsync(int serviceRequestId, string description, decimal usdCost, string status);
        Task DeleteServiceRequestAsync(int serviceRequestId);
    }
}
