using Domain.Flows;
using Domain.Flows.FlowComponents;

namespace UI.MVC.Models;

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