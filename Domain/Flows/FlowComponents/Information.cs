namespace Domain.Flows.FlowComponents;

public class Information : FlowNode
{
    private string text { get; set; }
    private FlowNode nextNode { get; set; }
    public bool active { get; set; }
}