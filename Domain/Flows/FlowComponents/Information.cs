namespace Domain.Flows.FlowComponents;

public class Information : FlowNode
{
    private string _text { get; set; }
    private FlowNode _nextNode { get; set; }
    public bool _active { get; set; }
}