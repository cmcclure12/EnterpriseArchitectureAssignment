using GLMS_ST10435598_POE.Models;

namespace GLMS_ST10435598_POE.Factories
{
    public interface IContractFactory
    {
        Contract CreateContract(int clientId, DateOnly startDate, DateOnly endDate, string serviceLevel, string contractPath);
    }
}
