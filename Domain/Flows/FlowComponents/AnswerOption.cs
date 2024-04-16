using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Domain.Flows.FlowComponents;

public class AnswerOption
{
    [Key] public int _id { get; set; }
    public string? _text { get; set; }
    
    public FlowNode? _nextNode { get; set; }
    
    public int Question_id { get; set; } 
    
    public int? NextNodeId { get; set; }
    
    public AnswerOption(string? text, FlowNode nextNode)
    {
        SetText(text);
        _nextNode = nextNode;
    }
    
    public AnswerOption(string? text)
    {
        SetText(text);
    }
    
    public string? GetText() => _text;
    
    public void SetText(string? newText)
    {
        _text = newText;
    }

    public AnswerOption()
    {
    }

    public FlowNode? GetNextNode() => _nextNode;
    
    public void SetNextNode(FlowNode nextNode)
    {
        _nextNode = nextNode;
    }
}