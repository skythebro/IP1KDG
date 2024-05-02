using Microsoft.AspNetCore.SignalR;

namespace Phygital.UI.Hubs;

public class FlowHub : Hub
{
    public async Task SendFlowStatus(int flowId, string status)
    {
        await Clients.All.SendAsync("ReceiveFlowStatus", flowId, status);
    }
    
    
}