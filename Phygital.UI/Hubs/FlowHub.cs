using Microsoft.AspNetCore.SignalR;

namespace Phygital.UI.Hubs;

public class FlowHub : Hub
{
    public async Task SendFlowStatus(int flowId, string status)
    {
        await Clients.All.SendAsync("ReceiveFlowStatus", flowId, status);
    }
    
    public async Task ReceiveAnswer(string answer)
    {
        // Send the answer to all connected clients
        await Clients.All.SendAsync("ReceiveAnswer", answer);
    }
    
    public async Task EndQuestion()
    {
        // Send a message to all connected clients
        await Clients.All.SendAsync("EndQuestion");
    }
    
    public async Task StartQuestion(string question)
    {
        // Send the question to all connected clients
        await Clients.All.SendAsync("StartQuestion", question);
    }
    
    
}