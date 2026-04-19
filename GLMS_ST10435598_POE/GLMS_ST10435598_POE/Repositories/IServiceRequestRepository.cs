using GLMS_ST10435598_POE.Models;

namespace GLMS_ST10435598_POE.Repositories
{
    public interface IServiceRequestRepository
    {
        Task<List<ServiceRequest>> GetAllServiceRequestsAsync();
        Task<ServiceRequest?> GetServiceRequestByIdAsync(int serviceRequestId);
        Task<List<ServiceRequest>> GetServiceRequestByContractIdAsync(int contractId);
        Task InsertServiceRequestAsync(ServiceRequest serviceRequest);
        Task DeleteServiceRequestAsync(int serviceRequestId);
        Task UpdateServiceRequestAsync(ServiceRequest serviceRequest);
        Task<bool> ServiceRequestExistsAsync(int serviceRequestId);

    }
}
