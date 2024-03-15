namespace Domain.Flows.FlowComponents;

public class Information : IFlowNode
{
    private string? _text { get; set; }
    private IFlowNode? _nextNode { get; set; }
    public int Id { get; set; }
    public bool _active { get; set; }

    protected Information(string text)
    {
        SetText(text);
        _active = true;
    }
    
    public Information()
    {
        _active = true;
    }
    
    public string? GetText() => _text;
    
    public void SetText(string newText)
    {
        _text = newText;
    }
    
    public IFlowNode? GetNextNode() => _nextNode;
    
    public void SetNextNode(IFlowNode nextNode)
    {
        _nextNode = nextNode;
    }
    
    public bool IsActive() => _active;
    
    public void ToggleActivation()
    {
        _active = !_active;
    }
}