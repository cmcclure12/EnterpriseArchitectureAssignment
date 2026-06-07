using GLMS_ST10435598_POE.Models;
using GLMS_ST10435598_POE.Repositories;

namespace GLMS_ST10435598_POE.Services
{
    public class ServiceRequestService:IServiceRequestService
    {
        private readonly IServiceRequestRepository _serviceRequestRepository;
        private readonly IContractRepository _contractRepository;
        private readonly CurrencyConversionService _currencyConversionService;

        public ServiceRequestService(IServiceRequestRepository serviceRequestRepository, IContractRepository contractRepository, CurrencyConversionService currencyConversionService)
        {
            _serviceRequestRepository = serviceRequestRepository;
            _contractRepository = contractRepository;
            _currencyConversionService = currencyConversionService;
        }
        //===========================================================================================//
        //For all these methods I call my repository methods as these are responsible for communicating with the database
        //Getting all service requests and getting them by contract and service request id
        public async Task<List<ServiceRequest>> GetAllServiceRequestsAsync() 
        {
            return await _serviceRequestRepository.GetAllServiceRequestsAsync();
        }


        public async Task<ServiceRequest?> GetServiceRequestByIdAsync(int serviceRequestId) 
        {
            if (serviceRequestId <= 0) 
            {
                throw new InvalidOperationException("Service Request ID must be greater than zero.");
            }
            var serviceRequest = await _serviceRequestRepository.GetServiceRequestByIdAsync(serviceRequestId);

            if (serviceRequest == null)
            {
                throw new InvalidOperationException("Service Request not found.");
            }
            return serviceRequest;

        }

        public async Task<List<ServiceRequest>> GetServiceRequestByContractIdAsync(int contractId) 
        {
            if (contractId <= 0)
            {
                throw new InvalidOperationException("Contract ID must be greater than zero.");
            }
            return await _serviceRequestRepository.GetServiceRequestByContractIdAsync(contractId);
        }
        //===========================================================================================//

        //Inserting, updating and deleting service requests
        public async Task InsertServiceRequestAsync(int contractId, string description, decimal usdCost, string status) 
        {
            if (string.IsNullOrEmpty(description)) 
            {
                throw new ArgumentException("Description cannot be empty");
            }
            if (usdCost <= 0) 
            {
                throw new ArgumentException("Please ensure cost is above 0");
            }

            var relatedContract = await _contractRepository.GetContractByIdAsync(contractId);
            if (relatedContract == null) 
            {
                throw new InvalidOperationException($"{contractId} was not found");
            }

            if(relatedContract.Status.Equals("Expired") || relatedContract.Status.Equals("On Hold")) 
            {
                throw new InvalidOperationException("Cannot add service request to a contract that is expired or on hold.");
            }
            
            var zarAmount = await _currencyConversionService.ConvertUsdToZar(usdCost);

            var newServiceRequest = new ServiceRequest
            {
                ContractId = contractId,
                Description = description,
                CostUsd = usdCost,
                Cost = zarAmount,
                Status = status
            };

            await _serviceRequestRepository.InsertServiceRequestAsync(newServiceRequest);

        }

        public async Task UpdateServiceRequestAsync(int serviceRequestId, string description, decimal usdCost, string status) 
        {
            if(serviceRequestId <= 0) 
            {
                throw new ArgumentException("Service Request ID must be greater than zero.");
            }

            var serviceRequestExists = await _serviceRequestRepository.ServiceRequestExistsAsync(serviceRequestId);
            if (!serviceRequestExists)
            {
                throw new InvalidOperationException("Service Request not found.");
            }

            if (string.IsNullOrEmpty(description))
            {
                throw new ArgumentException("Description cannot be empty");
            }
            if (usdCost <= 0)
            {
                throw new ArgumentException("Please ensure cost is above 0");
            }
            var serviceRequestToUpdate = await _serviceRequestRepository.GetServiceRequestByIdAsync(serviceRequestId);
            var newCost = await _currencyConversionService.ConvertUsdToZar(usdCost);

            serviceRequestToUpdate.Description = description;
            serviceRequestToUpdate.CostUsd = usdCost;
            serviceRequestToUpdate.Cost = newCost;
            serviceRequestToUpdate.Status = status;

            await _serviceRequestRepository.UpdateServiceRequestAsync(serviceRequestToUpdate);
        }

        public async Task DeleteServiceRequestAsync(int serviceRequestId) 
        {
            if(serviceRequestId <= 0) 
            {
                throw new ArgumentException("Service Request ID must be greater than zero.");
            }

            var serviceRequestExists = await _serviceRequestRepository.ServiceRequestExistsAsync(serviceRequestId);
            if (!serviceRequestExists)
            {
                throw new InvalidOperationException("Service Request not found.");
            }
            await _serviceRequestRepository.DeleteServiceRequestAsync(serviceRequestId);
        }

        //===========================================================================================//
    }
}
