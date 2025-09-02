namespace Prosoft.OnPremises.Esocial.Management.WindowsApp.Hubs
{
    using Microsoft.AspNetCore.SignalR;
    using System.Threading.Tasks;

    public class NotificationHub : Hub
    {

        public async Task SendNotification(string message)
        {
            await Clients.All.SendAsync("Feedback", message);
        }
    }
}
