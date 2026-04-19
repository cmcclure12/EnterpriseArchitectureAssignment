using GLMS_ST10435598_POE.Hubs;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Identity.Client;

namespace GLMS_ST10435598_POE.Observers
{
    public class ContractStatusNotifier: IContractNotifier
    {
        private readonly IHubContext<NotificationHub> _hubContext;
        private List<IContractObserver> _observers = new List<IContractObserver>();

        public ContractStatusNotifier(IHubContext<NotificationHub> hubContext, List<IContractObserver> observers)
        {
            _hubContext = hubContext;
            _observers = observers;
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
            await _hubContext.Clients.All.SendAsync("ReceivedNotification", $"Contract {contractId} status updated to {newStatus}");
        }
    }
}
