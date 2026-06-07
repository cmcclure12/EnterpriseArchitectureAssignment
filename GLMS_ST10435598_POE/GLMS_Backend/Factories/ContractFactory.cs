using GLMS_Backend.Models;

namespace GLMS_Backend.Factories
{
    public class ContractFactory: IContractFactory
    {
        // done so only valid contracts can be created
        public Contract CreateContract(int clientId, DateOnly startDate, DateOnly endDate, string serviceLevel, string contractPath)
        {
            if (endDate <= startDate) 
            {
                throw new ArgumentException("End date must be after start date.");
            }
            if (clientId <= 0) 
            {
                throw new ArgumentException("Please enter a valid client ID.");
            }
            if (string.IsNullOrEmpty(contractPath)) 
            {
                throw new ArgumentException("Please attach a contract");
            }
            if (string.IsNullOrEmpty(serviceLevel) || (!serviceLevel.Equals("Standard") && !serviceLevel.Equals("Premium") && !serviceLevel.Equals("Express")))
            {
                throw new ArgumentException("Ensure Service Level is Standard, Premium or Express");
            }
            return new Contract
            {
                ClientId = clientId,
                StartDate = startDate,
                EndDate = endDate,
                Status = "Draft", //All new contracts are automatically set to "Draft" status
                ServiceLevel = serviceLevel,
                ContractPath = contractPath
            };
        }
    }
}
