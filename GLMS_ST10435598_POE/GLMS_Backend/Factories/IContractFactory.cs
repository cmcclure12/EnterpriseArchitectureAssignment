using GLMS_Backend.Models;

namespace GLMS_Backend.Factories
{
    public interface IContractFactory
    {
        Contract CreateContract(int clientId, DateOnly startDate, DateOnly endDate, string serviceLevel, string contractPath);
    }
}
