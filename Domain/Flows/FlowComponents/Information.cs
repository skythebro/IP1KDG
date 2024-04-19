using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Domain.Flows.FlowComponents;

public class Information : FlowNode
{
    public string? _text { get; set; }
    public FlowNode? _nextNode { get; set; }
    public bool _active { get; set; }
    public int? NextNodeId { get; set; }
    
    public int Order { get; set; }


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
    
    public FlowNode? GetNextNode() => _nextNode;
    
    public void SetNextNode(FlowNode nextNode)
    {
        _nextNode = nextNode;
    }
    
    public bool IsActive() => _active;
    
    public void ToggleActivation()
    {
        _active = !_active;
    }
}