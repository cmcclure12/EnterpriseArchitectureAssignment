using GLMS_ST10435598_POE.Repositories;

namespace GLMS_ST10435598_POE.Observers
{
    public class ServiceRequestValidator:IContractObserver
    {
        private readonly IServiceRequestRepository _repository;
        public ServiceRequestValidator(IServiceRequestRepository repository)
        {
            _repository = repository;
        }

        public async Task UpdateInContractStatusAsync(int contractId, string newStatus) 
        {
            if (!(newStatus == "Expired" || newStatus == "On Hold"))
            {
                return;
            }

            var serviceRequests = await _repository.GetServiceRequestByContractIdAsync(contractId);
            if (serviceRequests == null || serviceRequests.Count == 0) 
            {
                return;
            }

            for (int i = 0; i < serviceRequests.Count; i++) 
            {
                serviceRequests[i].Status = "Blocked";
                await _repository.UpdateServiceRequestAsync(serviceRequests[i]);
            }
        }
    }
}
