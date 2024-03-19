using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Domain.Flows.FlowComponents;

public class Answer
{
    [Key] public int _id { get; set; }
    public string? _text { get; set; }
    [NotMapped]
    public IFlowNode? _nextNode { get; set; }
    
    public Answer(string? text, IFlowNode nextNode)
    {
        SetText(text);
        _nextNode = nextNode;
    }
    
    public Answer(string? text)
    {
        SetText(text);
    }
    
    public string GetText() => _text;
    
    public void SetText(string? newText)
    {
        _text = newText;
    }

    public Answer()
    {
    }

    public IFlowNode? GetNextNode() => _nextNode;
    
    public void SetNextNode(IFlowNode nextNode)
    {
        _nextNode = nextNode;
    }
    [NotMapped]
    public string NextNodeSerialized
    {
        get => JsonSerializer.Serialize(_nextNode);
        set => _nextNode = JsonSerializer.Deserialize<IFlowNode>(value);
    }
}