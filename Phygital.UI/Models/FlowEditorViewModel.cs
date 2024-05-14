namespace Phygital.UI.Models;

public class FlowEditorViewModel
{
    private string JsonFlow { get; set; }
    
    public FlowEditorViewModel(string jsonFlow)
    {
        JsonFlow = jsonFlow;
    }
    
    public string GetJsonFlow()
    {
        Console.WriteLine(JsonFlow);
        return JsonFlow;
    }
}