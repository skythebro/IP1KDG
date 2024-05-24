using Microsoft.AspNetCore.SignalR;


namespace Phygital.UI.Hubs;

public class FlowHub : Hub
{
    private static readonly Dictionary<string, string> GroupConnections = new Dictionary<string, string>();
    public async Task JoinGroup(string groupName)
    {
        // Save the connection ID and group name
        GroupConnections[Context.ConnectionId] = groupName;

        await Groups.AddToGroupAsync(Context.ConnectionId, groupName);
    }
    
    public async Task SendFlowSelection(string groupName)
    {
        // Handle flow selection message
        // You can broadcast this message to all connected clients or handle it as needed
        // For example, you can update the StartFlowGuide page with the received flowId and guideName
        await Clients.All.SendAsync("ReceiveGuideFlowSelection", groupName);
    }

    public override async Task OnDisconnectedAsync(Exception exception)
    {
        // Remove the connection from the group on disconnection
        if (GroupConnections.TryGetValue(Context.ConnectionId, out string groupName))
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupName);
            GroupConnections.Remove(Context.ConnectionId);
        }

        await base.OnDisconnectedAsync(exception);
    }

    public async Task SendFlowStatus(int flowId, string status)
    {
        // Send the flow status to all connected clients
        if (GroupConnections.TryGetValue(Context.ConnectionId, out string groupName))
        {
            await Clients.Group(groupName).SendAsync("ReceiveFlowStatus", flowId, status);
        }
    }

    public async Task ReceiveAnswer(string answer)
    {
        // Send the answer to all connected clients
        if (GroupConnections.TryGetValue(Context.ConnectionId, out string groupName))
        {
            await Clients.Group(groupName).SendAsync("ReceiveAnswer", answer);
        }
    }

    public async Task EndQuestion()
    {
        // Send a message to all connected clients
        if (GroupConnections.TryGetValue(Context.ConnectionId, out string groupName))
        {
            await Clients.Group(groupName).SendAsync("EndQuestion");
        }
    }

    public async Task StartQuestion(string question)
    {
        // Send the question to all connected clients
        if (GroupConnections.TryGetValue(Context.ConnectionId, out string groupName))
        {
            await Clients.Group(groupName).SendAsync("StartQuestion", question);
        }
    }
}