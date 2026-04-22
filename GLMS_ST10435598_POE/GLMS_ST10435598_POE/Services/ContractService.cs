using GLMS_ST10435598_POE.Factories;
using GLMS_ST10435598_POE.Hubs;
using GLMS_ST10435598_POE.Models;
using GLMS_ST10435598_POE.Observers;
using GLMS_ST10435598_POE.Repositories;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.SignalR;

namespace GLMS_ST10435598_POE.Services
{
    public class ContractService: IContractService
    {
        private readonly IContractRepository _contractRepository;
        private readonly IClientRepository _clientRepository;
        private readonly IContractFactory _contractFactory;
        private readonly IFileService _fileService;
        private readonly IHubContext<NotificationHub> _hubContext;
        private readonly IServiceRequestRepository _serviceRequestRepository;

        public ContractService(IContractRepository contractRepository, IClientRepository clientRepository, IContractFactory contractFactory, IFileService fileService, IHubContext<NotificationHub> hubContext, IServiceRequestRepository serviceRequestRepository)
        {
            _contractRepository = contractRepository;
            _clientRepository = clientRepository;
            _contractFactory = contractFactory;
            _fileService = fileService;
            _hubContext = hubContext;
            _serviceRequestRepository = serviceRequestRepository;
        }
        //Getting contracts by different parameters
        public async Task <List<Contract>> GetAllContractsAsync()
        {
            return await _contractRepository.GetAllContractsAsync();
        }

        public async Task<Contract?> GetContractByContractIdAsync(int contractId)
        {
            if (contractId < 0 || contractId == 0) 
            {
                throw new InvalidOperationException("Contract ID cannot be negative or zero.");
            }
            
            var contractById = await _contractRepository.GetContractByIdAsync(contractId);
            if(contractById == null) 
            {
                throw new InvalidOperationException("Contract with the provided ID does not exist.");
            } 
            return contractById;
        }
        //filtering contracts by date range and status
        public async Task<List<Contract>> GetContractsByFilterAsync(DateOnly? startDate, DateOnly? endDate, string? status) 
        {
            return await _contractRepository.GetContractsByFilterAsync(startDate, endDate, status);

        }
        
        //Getting active contracts
        public async Task<List<Contract>> GetActiveContractsAsync() 
        {
            return await _contractRepository.GetContractsByStatusAsync("Active");
        }

        public async Task <List<Contract>> GetContractByClientIdAsync(int clientId) 
        {
            if (clientId <= 0 ) 
            {
                throw new InvalidOperationException("Client ID cannot be negative or zero.");
            }
            return await _contractRepository.GetContractsByClientIdAsync(clientId);
        }


        public async Task InsertContractAsync(int clientId, DateOnly startDate, DateOnly endDate, string serviceLevel, IFormFile contractPdf)
        { 
            string uniqueFileName;
            var clientExists = await _clientRepository.ClientExistsAsync(clientId);
            
            if (!clientExists) 
            {
                throw new InvalidOperationException("Client with the provided ID does not exist.");
            }

            try
            {
                uniqueFileName = await _fileService.SaveContractFile(contractPdf, clientId);
                
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("An error occurred while saving the contract file.", ex);
            }

            try
            {
                 var createdContract = _contractFactory.CreateContract(clientId, startDate, endDate, serviceLevel, uniqueFileName);
                await _contractRepository.InsertContractAsync(createdContract);
            }
            catch (Exception ex)
            {
                await _fileService.DeleteContractFile(uniqueFileName); // deleting uploaded file if contract creation fails to make sure there arent duplicate files 
                throw new InvalidOperationException("An error occurred while creating the contract.", ex);
                
            }


        }


        public async Task UpdateContractAsync(int contractId, int clientId, DateOnly startDate, DateOnly endDate, string serviceLevel) 
        {
            var contractExists = await _contractRepository.ContractExistsAsync(contractId);
            if (!contractExists) 
            {
                throw new InvalidOperationException("Contract with the provided ID does not exist.");
            }

            if (endDate <= startDate)
            {
                throw new ArgumentException("End date must be after start date.");
            }
            if (string.IsNullOrEmpty(serviceLevel) || (!serviceLevel.Equals("Standard") && !serviceLevel.Equals("Premium") && !serviceLevel.Equals("Express")))
            {
                throw new ArgumentException("Ensure Service Level is Standard, Premium or Express");
            }
             var contractToUpdate = await _contractRepository.GetContractByIdAsync(contractId);
            contractToUpdate.StartDate = startDate;
            contractToUpdate.EndDate = endDate;
            contractToUpdate.ServiceLevel = serviceLevel;
            await _contractRepository.UpdateContractAsync(contractToUpdate);

        }

        public async Task UpdateContractStatusAsync(int contractId, string newStatus) 
        {
            if(newStatus != "Active" && newStatus != "Expired" && newStatus != "On Hold" && newStatus !="Draft") 
            {
                throw new ArgumentException("Invalid status. Status must be 'Active', 'Expired', 'On Hold', or 'Draft'.");
            }

                var contractExists = await _contractRepository.ContractExistsAsync(contractId);
            if (!contractExists) 
            { 
                throw new ArgumentException("Contract with the provided ID does not exist.");
            }

            

            await _contractRepository.UpdateStatusAsync(contractId, newStatus);
            if(newStatus == "Expired" || newStatus == "On Hold") 
            {
                var serviceRequests = await _serviceRequestRepository.GetServiceRequestByContractIdAsync(contractId);
                if (serviceRequests != null && serviceRequests.Count > 0) 
                {
                    for (int i = 0; i < serviceRequests.Count; i++) 
                    {
                        serviceRequests[i].Status = "Blocked";
                        await _serviceRequestRepository.UpdateServiceRequestAsync(serviceRequests[i]);
                    }
                }
            }
            await _hubContext.Clients.All.SendAsync("ContractStatusUpdated", contractId, newStatus); // notifying clients in real time of contract status change



        }

        public async Task DeleteContractAsync(int contractId) 
        {
            var contract = await _contractRepository.GetContractByIdAsync(contractId);
          
            if(contract == null) 
            {
                throw new InvalidOperationException("Contract with the provided ID does not exist.");
            }
            var fileName = contract.ContractPath;
            await _contractRepository.DeleteContractAsync(contractId);
            await _fileService.DeleteContractFile(fileName);
        }

    }
}
