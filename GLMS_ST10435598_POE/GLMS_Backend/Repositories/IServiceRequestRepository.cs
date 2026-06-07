using GLMS_Backend.Models;

namespace GLMS_Backend.Repositories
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
