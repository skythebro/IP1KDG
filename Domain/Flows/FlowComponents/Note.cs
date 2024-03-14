using System;

namespace Domain.Flows.FlowComponents;

public class Note : IFlowNode
{
    private string? _text { get; set; }
    private DateTime _time { get; set; }
    
    public Note()
    {
    }

    public Note(string text, DateTime time)
    {
        _text = text;
        _time = time;
    }

    public bool _active { get; set; }
}