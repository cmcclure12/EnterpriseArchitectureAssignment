using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.SignalR.Client;

namespace GLMS_ST10435598_POE.Services
{
    public class NotificationService
    {
        private readonly NavigationManager _navigation;
        private HubConnection? _hubConnection;

        //public event Action<string>? OnMessageReceived;
        public event Func<int, string, Task>? OnMessageReceived;

        public NotificationService(NavigationManager navigation)
        {
            _navigation = navigation;
        }
        
        //Reference for this is the RazorTut done in class
        public async Task StartAsync()
        {
            if (_hubConnection != null)
                return;

            _hubConnection = new HubConnectionBuilder()
                .WithUrl(_navigation.ToAbsoluteUri("/notificationHub"))
                .WithAutomaticReconnect()
                .Build();

            _hubConnection.On<int, string>("ContractStatusUpdated", async (contractId, newStatus) =>
            {
                if (OnMessageReceived != null)
                {
                    await OnMessageReceived.Invoke(contractId, newStatus);
                }
            });

            await _hubConnection.StartAsync();
        }
    }
}
