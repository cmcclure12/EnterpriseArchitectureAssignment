using GLMS_ST10435598_POE.Hubs;
using Microsoft.AspNetCore.SignalR;
//using Microsoft.Identity.Client;

namespace GLMS_ST10435598_POE.Observers
{
    public class ContractStatusNotifier: IContractNotifier
    {
        private readonly IHubContext<NotificationHub> _hubContext;
        private readonly List<IContractObserver> _observers = new List<IContractObserver>();

        public ContractStatusNotifier(IHubContext<NotificationHub> hubContext, IEnumerable<IContractObserver> observers)
        {
            _hubContext = hubContext;
            _observers = observers.ToList();
        }

        public void RegisterObserver(IContractObserver observer)
        {
            _observers.Add(observer);
        }

        public async Task NotifyObserverAsync(int contractId, string newStatus) 
        {
            foreach (var observer in _observers) 
            {
                await observer.UpdateInContractStatusAsync(contractId, newStatus);
            }
            //await _hubContext.Clients.All.SendAsync("ContractStatusUpdated", $"Contract {contractId} status updated to {newStatus}");
            await _hubContext.Clients.All.SendAsync("ContractStatusUpdated", contractId, newStatus);
        }
    }
}
