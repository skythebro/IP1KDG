namespace Phygital.UI.Models;

public class FlowEditorViewModel
{
    private string JsonFlow { get; set; }
    
    private int FlowId { get; set; }
    
    public FlowEditorViewModel(string jsonFlow, int flowId)
    {
        JsonFlow = jsonFlow;
        FlowId = flowId;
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