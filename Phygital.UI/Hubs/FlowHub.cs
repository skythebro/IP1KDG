using Microsoft.AspNetCore.SignalR;


namespace Phygital.UI.Hubs;

public class FlowHub : Hub
{
    private static readonly Dictionary<string, string> GroupConnections = new Dictionary<string, string>();
    
    public Task Ping()
    {
        return Task.CompletedTask;
    }
    public async Task JoinGroup(string groupName)
    {
        GroupConnections[Context.ConnectionId] = groupName;

        await Groups.AddToGroupAsync(Context.ConnectionId, groupName);
    }
    
    public async Task SendFlowSelection(string groupName)
    {
        await Clients.All.SendAsync("ReceiveGuideFlowSelection", groupName);
    }

    public override async Task OnDisconnectedAsync(Exception exception)
    {
        if (GroupConnections.TryGetValue(Context.ConnectionId, out string groupName))
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupName);
            GroupConnections.Remove(Context.ConnectionId);
        }

        await base.OnDisconnectedAsync(exception);
    }

    public async Task SendFlowStatus(int flowId, string status)
    {
        if (GroupConnections.TryGetValue(Context.ConnectionId, out string groupName))
        {
            await Clients.Group(groupName).SendAsync("ReceiveFlowStatus", flowId, status);
        }
    }

    public async Task ReceiveAnswer(string answer)
    {
        if (GroupConnections.TryGetValue(Context.ConnectionId, out string groupName))
        {
            await Clients.Group(groupName).SendAsync("ReceiveAnswer", answer);
        }
    }

    public async Task EndQuestion()
    {
        if (GroupConnections.TryGetValue(Context.ConnectionId, out string groupName))
        {
            await Clients.Group(groupName).SendAsync("EndQuestion");
        }
    }

    public async Task StartQuestion(string question)
    {
        if (GroupConnections.TryGetValue(Context.ConnectionId, out string groupName))
        {
            await Clients.Group(groupName).SendAsync("StartQuestion");
        }
    }
}