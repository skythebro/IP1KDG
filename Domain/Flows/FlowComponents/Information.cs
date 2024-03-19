using System.ComponentModel.DataAnnotations;

namespace Domain.Flows.FlowComponents;

public class Information : IFlowNode
{
    [Key]
    public int _id { get; set; }
    public string? _text { get; set; }
    public IFlowNode? _nextNode { get; set; }
    public bool _active { get; set; }

    public Information(string? text)
    {
        SetText(text);
    }
    
    public Information()
    {
    }

    public string? GetText() => _text;
    
    public void SetText(string? newText)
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