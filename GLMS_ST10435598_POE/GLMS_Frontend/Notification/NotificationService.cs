using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.SignalR.Client;

namespace GLMS_Frontend.Notification
{
    public class NotificationService
    {
        //private readonly NavigationManager _navigation;
        private readonly string _backendUrl;
        private HubConnection? _hubConnection;

        //public event Action<string>? OnMessageReceived;
        public event Func<int, string, Task>? OnMessageReceived;

        public NotificationService(string backendUrl)
        {
            _backendUrl = backendUrl;
        }
        
        //Reference for this is the RazorTut done in class
        public async Task StartAsync()
        {
            if (_hubConnection != null)
                return;

            _hubConnection = new HubConnectionBuilder()
                .WithUrl($"{_backendUrl}/notificationHub")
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
