using System.ComponentModel.DataAnnotations;

namespace Phygital.Domain.Flows.FlowComponents;

public class AnswerOption
{
    [Key] public int _id { get; set; }
    public string _text { get; set; }

    public FlowNode _nextNode { get; set; }

    public int Question_id { get; set; }

    public int? NextNodeId { get; set; }

    public AnswerOption(string text, FlowNode nextNode)
    {
        SetText(text);
        _nextNode = nextNode;
    }

    public AnswerOption(string text)
    {
        SetText(text);
    }

    public AnswerOption()
    {
    }

    public string GetText() => _text;

    public void SetText(string newText)
    {
        _text = newText;
    }

    public FlowNode GetNextNode() => _nextNode;

    public void SetNextNode(FlowNode nextNode)
    {
        _nextNode = nextNode;
    }
}