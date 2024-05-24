using System.Text.Json.Nodes;

namespace Phygital.UI.Models;

public class FlowEditorViewModel
{
    private string JsonFlow { get; set; }
    
    private int FlowId { get; set; }
    public string FlowTitle { get; set; }
    
    public FlowEditorViewModel(string jsonFlow, int flowId, string flowTitle)
    {
        JsonFlow = jsonFlow.ToString();
        FlowId = flowId;
        FlowTitle = flowTitle;
    }
    
    public string GetJsonFlow()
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