using System.Text.Json.Nodes;
using Phygital.Domain.Flows;
using Phygital.Domain.Flows.FlowComponents;

namespace Phygital.UI.Models;

public class FlowEditorViewModel
{
    private JsonNode JsonFlow { get; set; }
    
    private int FlowId { get; set; }
    public string FlowTitle { get; set; }
    
    public FlowEditorViewModel(JsonNode jsonFlow, int flowId, string flowTitle)
    {
        JsonFlow = jsonFlow;
        FlowId = flowId;
        FlowTitle = flowTitle;
    }
    
    public JsonNode GetJsonFlow()
    {
        Console.WriteLine(JsonFlow);
        return JsonFlow;
    }
    
    public int GetFlowId()
    {
        Console.WriteLine(FlowId);
        return FlowId;
    }
}