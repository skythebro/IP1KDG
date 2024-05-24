using System.Collections.Concurrent;
using Microsoft.AspNetCore.SignalR;
using Phygital.BL;
using Phygital.Domain.Flows;

namespace Phygital.UI.Hubs;

public class FlowHub : Hub
{
    private readonly IFlowManager _flowManager;

    private static readonly ConcurrentDictionary<string, List<string>> _connections =
        new ConcurrentDictionary<string, List<string>>();


    public FlowHub(IFlowManager flowManager)
    {
        _flowManager = flowManager;
    }

    // public override async Task OnConnectedAsync()
    // {
    //     Console.WriteLine("Connected");
    //     var uniqueIdentifier = Context.GetHttpContext()!.Request.Cookies["UniqueIdentifier"];
    //
    //     if (string.IsNullOrEmpty(uniqueIdentifier))
    //     {
    //         Console.WriteLine("No unique identifier found");
    //         // The client didn't provide a unique identifier, so generate a new one
    //         uniqueIdentifier = Guid.NewGuid().ToString();
    //
    //         var newIdentifier = new UniqueIdentifier
    //         {
    //             Identifier = uniqueIdentifier
    //         };
    //
    //         _flowManager.AddUniqueIdentifier(newIdentifier);
    //
    //         // Send the new unique identifier to the client
    //     }
    //
    //     await Clients.Client(Context.ConnectionId).SendAsync("ReceiveUniqueIdentifier", uniqueIdentifier);
    //
    //     Console.WriteLine("Unique identifier: " + uniqueIdentifier);
    //
    //     await base.OnConnectedAsync();
    // }
    //
    // public override async Task OnDisconnectedAsync(Exception exception)
    // {
    //     var uniqueIdentifier = Context.GetHttpContext().Request.Query["id"];
    //     if (!string.IsNullOrEmpty(uniqueIdentifier) && _connections.TryGetValue(uniqueIdentifier, out var connections))
    //     {
    //         connections.Remove(Context.ConnectionId);
    //         if (connections.Count == 0)
    //         {
    //             _connections.TryRemove(uniqueIdentifier, out _);
    //         }
    //     }
    //
    //     await base.OnDisconnectedAsync(exception);
    // }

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