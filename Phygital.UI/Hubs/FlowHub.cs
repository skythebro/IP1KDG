namespace UI.MVC.Hubs;

using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

public class FlowHub : Hub
{
    public async Task SendFlowStatus(int flowId, string status)
    {
        await Clients.All.SendAsync("ReceiveFlowStatus", flowId, status);
    }
    
    
}